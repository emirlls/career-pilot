using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Entities.Documents;
using CareerPilot.Enums;
using CareerPilot.LiveUpdates;
using CareerPilot.Managers.Documents;
using CareerPilot.Profiles.Documents;
using CareerPilot.Repositories.Documents;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus.Local;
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
    private readonly IResumeParseRepository _resumeParseRepository;
    private readonly IResumeDocumentRepository _resumeDocumentRepository;
    private readonly IResumeParsingProvider _resumeParsingProvider;
    private readonly ResumeDocumentManager _resumeDocumentManager;
    private readonly ResumeParseMapper _resumeParseMapper;
    private readonly IDataFilter _dataFilter;
    private readonly IUnitOfWorkManager _unitOfWorkManager;
    private readonly IClock _clock;
    private readonly ILocalEventBus _localEventBus;
    private readonly LocalModelGate _localModelGate;

    public ILogger<ResumeParseProcessor> Logger { get; set; } = NullLogger<ResumeParseProcessor>.Instance;

    public ResumeParseProcessor(
        IResumeParseRepository resumeParseRepository,
        IResumeDocumentRepository resumeDocumentRepository,
        IResumeParsingProvider resumeParsingProvider,
        ResumeDocumentManager resumeDocumentManager,
        ResumeParseMapper resumeParseMapper,
        IDataFilter dataFilter,
        IUnitOfWorkManager unitOfWorkManager,
        IClock clock,
        LocalModelGate localModelGate,
        ILocalEventBus localEventBus
    )
    {
        _resumeParseRepository = resumeParseRepository;
        _resumeDocumentRepository = resumeDocumentRepository;
        _resumeParsingProvider = resumeParsingProvider;
        _resumeDocumentManager = resumeDocumentManager;
        _resumeParseMapper = resumeParseMapper;
        _dataFilter = dataFilter;
        _unitOfWorkManager = unitOfWorkManager;
        _clock = clock;
        _localEventBus = localEventBus;
        _localModelGate = localModelGate;
    }

    /// <returns><c>false</c> when no parse was due.</returns>
    public async Task<bool> ProcessNextAsync(CancellationToken cancellationToken = default)
    {
        // The item is claimed only once the model is free, so a queued item stays pending.
        await using var slot = await _localModelGate.EnterAsync(LocalModelPriority.Background, cancellationToken);
        using (_dataFilter.Disable<IMultiTenant>())
        {
            var parse = await ClaimNextAsync(cancellationToken);
            if (parse is null)
            {
                return false;
            }

            var result = await ParseAsync(parse, cancellationToken);
            using var unitOfWork = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true);
            if (result.Succeeded)
            {
                var blobName = await _resumeDocumentManager.SaveExtractedTextAsync(parse, result.ExtractedText!, cancellationToken);
                parse.Complete(blobName, result.ParsedResultJson!, result.ModelName!, result.PromptVersion!, _clock.Now);
            }
            else if (result.Failure!.IsTransient)
            {
                parse.RetryOrFail(result.Failure.Code, _clock.Now);
            }
            else
            {
                parse.Fail(result.Failure.Code, _clock.Now);
            }

            await _resumeParseRepository.UpdateAsync(parse, autoSave: true, cancellationToken);
            await AnnounceIfFinishedAsync(parse, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return true;
        }
    }

    private async Task AnnounceIfFinishedAsync(ResumeParse parse, CancellationToken cancellationToken)
    {
        if (parse.Status is not (ResumeParseStatus.Completed or ResumeParseStatus.Failed))
        {
            return;
        }

        var document = await _resumeDocumentRepository.FindAsync(parse.ResumeDocumentId, cancellationToken: cancellationToken);
        await _localEventBus.PublishAsync(new WorkFinishedEto(
            parse.UserId, parse.TenantId, LiveEventKind.ResumeAnalysis, parse.ResumeDocumentId, document?.FileName,
            parse.Status == ResumeParseStatus.Completed, parse.FailureCode));
    }

    private async Task<ResumeParse?> ClaimNextAsync(CancellationToken cancellationToken)
    {
        using var unitOfWork = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true);
        var now = _clock.Now;
        var staleBefore = now.AddMinutes(-ResumeParseConstants.StaleProcessingMinutes);
        var parse = await _resumeParseRepository.FindNextDueAsync(now, staleBefore, cancellationToken);
        if (parse is not null)
        {
            parse.Start(now, staleBefore);
            await _resumeParseRepository.UpdateAsync(parse, autoSave: true, cancellationToken);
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
        using (var unitOfWork = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: false))
        {
            document = await _resumeDocumentRepository.FindAsync(parse.ResumeDocumentId, cancellationToken: cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
        }

        if (document is null)
        {
            return ResumeParsingResult.Failed(new AiServiceFailure(ExceptionCodes.ResumeDocument.NotFound, IsTransient: false));
        }

        var file = await _resumeDocumentManager.GetFileAsync(document, cancellationToken);
        await using (file.Content)
        {
            return await _resumeParsingProvider.ParseAsync(file.FileName, file.ContentType, file.Content, cancellationToken);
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
