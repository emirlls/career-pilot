using System.Text;
using System.Text.Json;
using CareerPilot.Constants;
using CareerPilot.Entities.Documents;
using CareerPilot.Enums.Documents;
using CareerPilot.Managers.Documents;
using CareerPilot.Repositories.Documents;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Timing;
using Volo.Abp.Uow;

namespace CareerPilot.AI;

public sealed class ResumeParseProcessor : IResumeParseProcessor, ITransientDependency
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IResumeParseRepository resumeParseRepository;
    private readonly IResumeDocumentRepository resumeDocumentRepository;
    private readonly ILocalAiResumeClient localAiResumeClient;
    private readonly ResumeDocumentStorageManager resumeDocumentStorageManager;
    private readonly ICurrentTenant currentTenant;
    private readonly IDataFilter<IMultiTenant> multiTenantFilter;
    private readonly IUnitOfWorkManager unitOfWorkManager;
    private readonly IClock clock;

    public ResumeParseProcessor(
        IResumeParseRepository resumeParseRepository,
        IResumeDocumentRepository resumeDocumentRepository,
        ILocalAiResumeClient localAiResumeClient,
        ResumeDocumentStorageManager resumeDocumentStorageManager,
        ICurrentTenant currentTenant,
        IDataFilter<IMultiTenant> multiTenantFilter,
        IUnitOfWorkManager unitOfWorkManager,
        IClock clock)
    {
        this.resumeParseRepository = resumeParseRepository;
        this.resumeDocumentRepository = resumeDocumentRepository;
        this.localAiResumeClient = localAiResumeClient;
        this.resumeDocumentStorageManager = resumeDocumentStorageManager;
        this.currentTenant = currentTenant;
        this.multiTenantFilter = multiTenantFilter;
        this.unitOfWorkManager = unitOfWorkManager;
        this.clock = clock;
    }

    public async Task<bool> ProcessNextAsync(CancellationToken cancellationToken = default)
    {
        var parse = await ClaimNextAsync(cancellationToken);
        if (parse is null)
        {
            return false;
        }

        var document = await GetDocumentAsync(parse, cancellationToken);
        if (document is null)
        {
            parse.Fail(ExceptionCodes.ResumeDocument.NotFound, clock.Now);
            await SaveParseAsync(parse, cancellationToken);
            return true;
        }

        LocalAiResumeResult result;
        try
        {
            await using var originalContent = await resumeDocumentStorageManager.GetAsync(
                document.BlobName, cancellationToken);
            result = await localAiResumeClient.ParseAsync(
                document.FileName, document.ContentType, originalContent, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception) when (exception is HttpRequestException or IOException or TaskCanceledException)
        {
            parse.RetryOrFail(ExceptionCodes.LocalAiService.Unavailable, clock.Now);
            await SaveParseAsync(parse, cancellationToken);
            return true;
        }

        if (!result.Succeeded)
        {
            if (result.Retryable)
            {
                parse.RetryOrFail(result.FailureCode ?? ExceptionCodes.LocalAiService.Unavailable, clock.Now);
            }
            else
            {
                parse.Fail(result.FailureCode ?? ExceptionCodes.LocalAiService.InvalidResponse, clock.Now);
            }

            await SaveParseAsync(parse, cancellationToken);
            return true;
        }

        var extractedTextBlobName = $"extracted-{parse.Id:N}";
        await using var extractedTextStream = new MemoryStream(Encoding.UTF8.GetBytes(result.ExtractedText!));
        await resumeDocumentStorageManager.SaveAsync(extractedTextBlobName, extractedTextStream, cancellationToken);
        var parsedResultJson = JsonSerializer.Serialize(result.ParsedResume, JsonOptions);
        parse.Complete(extractedTextBlobName, parsedResultJson,
            result.ModelName!, result.PromptVersion!, clock.Now);
        try
        {
            await SaveParseAsync(parse, cancellationToken);
        }
        catch
        {
            await resumeDocumentStorageManager.DeleteAsync(extractedTextBlobName, cancellationToken);
            throw;
        }

        return true;
    }

    private async Task<ResumeParse?> ClaimNextAsync(CancellationToken cancellationToken)
    {
        using (currentTenant.Change(null))
        using (multiTenantFilter.Disable())
        using (var unitOfWork = unitOfWorkManager.Begin(requiresNew: true, isTransactional: false))
        {
            var parse = await resumeParseRepository.FindNextPendingOrStaleAsync(
                clock.Now.AddMinutes(-30), clock.Now, cancellationToken);
            if (parse is null)
            {
                await unitOfWork.CompleteAsync(cancellationToken);
                return null;
            }

            parse.Start(clock.Now, clock.Now.AddMinutes(-30));
            await resumeParseRepository.UpdateAsync(parse, autoSave: true, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return parse;
        }
    }

    private async Task<ResumeDocument?> GetDocumentAsync(ResumeParse parse, CancellationToken cancellationToken)
    {
        using (currentTenant.Change(parse.TenantId))
        using (var unitOfWork = unitOfWorkManager.Begin(requiresNew: true, isTransactional: false))
        {
            var document = await resumeDocumentRepository.FindByIdAsync(parse.ResumeDocumentId, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return document;
        }
    }

    private async Task SaveParseAsync(ResumeParse parse, CancellationToken cancellationToken)
    {
        using (currentTenant.Change(parse.TenantId))
        using (var unitOfWork = unitOfWorkManager.Begin(requiresNew: true, isTransactional: false))
        {
            await resumeParseRepository.UpdateAsync(parse, autoSave: true, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
        }
    }
}
