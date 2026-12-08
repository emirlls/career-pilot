using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Entities.Documents;
using CareerPilot.Managers.Documents;
using CareerPilot.Profiles.Documents;
using CareerPilot.Repositories.Documents;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Timing;
using Volo.Abp.Uow;

namespace CareerPilot.Processors;

/// <summary>
/// Runs one queued resume parse: claims it, sends the stored file to the local AI service outside any transaction
/// and saves the extracted text and the structured draft. Transient runtime errors are retried with backoff.
/// </summary>
public class ResumeParseProcessor : ITransientDependency
{
    private readonly IResumeParseRepository _iResumeParseRepository;
    private readonly IResumeDocumentRepository _iResumeDocumentRepository;
    private readonly IResumeParsingProvider _iResumeParsingProvider;
    private readonly ResumeDocumentManager _resumeDocumentManager;
    private readonly ResumeParseMapper _resumeParseMapper;
    private readonly IDataFilter _iDataFilter;
    private readonly IUnitOfWorkManager _iUnitOfWorkManager;
    private readonly IClock _iClock;

    public ILogger<ResumeParseProcessor> Logger { get; set; } = NullLogger<ResumeParseProcessor>.Instance;

    public ResumeParseProcessor(
        IResumeParseRepository resumeParseRepository,
        IResumeDocumentRepository resumeDocumentRepository,
        IResumeParsingProvider resumeParsingProvider,
        ResumeDocumentManager resumeDocumentManager,
        ResumeParseMapper resumeParseMapper,
        IDataFilter dataFilter,
        IUnitOfWorkManager unitOfWorkManager,
        IClock clock
    )
    {
        _iResumeParseRepository = resumeParseRepository;
        _iResumeDocumentRepository = resumeDocumentRepository;
        _iResumeParsingProvider = resumeParsingProvider;
        _resumeDocumentManager = resumeDocumentManager;
        _resumeParseMapper = resumeParseMapper;
        _iDataFilter = dataFilter;
        _iUnitOfWorkManager = unitOfWorkManager;
        _iClock = clock;
    }

    /// <returns><c>false</c> when no parse was due.</returns>
    public async Task<bool> ProcessNextAsync(CancellationToken cancellationToken = default)
    {
        using (_iDataFilter.Disable<IMultiTenant>())
        {
            var parse = await ClaimNextAsync(cancellationToken);
            if (parse is null)
            {
                return false;
            }

            var result = await ParseAsync(parse, cancellationToken);
            using var unitOfWork = _iUnitOfWorkManager.Begin(requiresNew: true, isTransactional: true);
            if (result.Succeeded)
            {
                var blobName = await _resumeDocumentManager.SaveExtractedTextAsync(parse, result.ExtractedText!, cancellationToken);
                parse.Complete(blobName, result.ParsedResultJson!, result.ModelName!, result.PromptVersion!, _iClock.Now);
            }
            else if (result.Failure!.IsTransient)
            {
                parse.RetryOrFail(result.Failure.Code, _iClock.Now);
            }
            else
            {
                parse.Fail(result.Failure.Code, _iClock.Now);
            }

            await _iResumeParseRepository.UpdateAsync(parse, autoSave: true, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return true;
        }
    }

    private async Task<ResumeParse?> ClaimNextAsync(CancellationToken cancellationToken)
    {
        using var unitOfWork = _iUnitOfWorkManager.Begin(requiresNew: true, isTransactional: true);
        var now = _iClock.Now;
        var staleBefore = now.AddMinutes(-ResumeParseConstants.StaleProcessingMinutes);
        var parse = await _iResumeParseRepository.FindNextDueAsync(now, staleBefore, cancellationToken);
        if (parse is not null)
        {
            parse.Start(now, staleBefore);
            await _iResumeParseRepository.UpdateAsync(parse, autoSave: true, cancellationToken);
        }

        await unitOfWork.CompleteAsync(cancellationToken);
        return parse;
    }

    private async Task<ParseOutcome> ParseAsync(ResumeParse parse, CancellationToken cancellationToken)
    {
        try
        {
            var result = await SendToAiServiceAsync(parse, cancellationToken);
            if (!result.Succeeded)
            {
                return ParseOutcome.Failed(result.Failure!);
            }

            var parsedResultJson = _resumeParseMapper.SerializeResult(result.ParsedResume!);
            return new ParseOutcome(result.ModelName, result.PromptVersion, result.ExtractedText, parsedResultJson, null);
        }
        catch (BusinessException)
        {
            return ParseOutcome.Failed(LocalAiResponseClassifier.InvalidResponse);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            Logger.LogWarning(exception, "Resume parse {ResumeParseId} could not be processed.", parse.Id);
            return ParseOutcome.Failed(LocalAiResponseClassifier.Unavailable);
        }
    }

    private async Task<ResumeParsingResult> SendToAiServiceAsync(ResumeParse parse, CancellationToken cancellationToken)
    {
        ResumeDocument? document;
        using (var unitOfWork = _iUnitOfWorkManager.Begin(requiresNew: true, isTransactional: false))
        {
            document = await _iResumeDocumentRepository.FindAsync(parse.ResumeDocumentId, cancellationToken: cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
        }

        if (document is null)
        {
            return ResumeParsingResult.Failed(new AiServiceFailure(ExceptionCodes.ResumeDocument.NotFound, IsTransient: false));
        }

        var file = await _resumeDocumentManager.GetFileAsync(document, cancellationToken);
        await using (file.Content)
        {
            return await _iResumeParsingProvider.ParseAsync(file.FileName, file.ContentType, file.Content, cancellationToken);
        }
    }

    private sealed record ParseOutcome(
        string? ModelName,
        string? PromptVersion,
        string? ExtractedText,
        string? ParsedResultJson,
        AiServiceFailure? Failure
    )
    {
        public bool Succeeded => Failure is null;

        public static ParseOutcome Failed(AiServiceFailure failure) => new(null, null, null, null, failure);
    }
}
