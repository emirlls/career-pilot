using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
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
/// Runs one queued resume parse in two stages, each outside any transaction: the overview (with the extracted text) is
/// saved and announced first, so the user sees it while the work history is read. A retry after a failed history
/// reads only the history again, from the saved text. Transient runtime errors are retried with backoff.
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

            var document = await FindDocumentAsync(parse, cancellationToken);
            var outcome = await RunGuardedAsync(parse, () => ParseAsync(parse, document, cancellationToken));
            await FinishAsync(parse, document, outcome, cancellationToken);
            return true;
        }
    }

    private async Task<StageOutcome> ParseAsync(ResumeParse parse, ResumeDocument? document, CancellationToken cancellationToken)
    {
        var overview = await LoadOverviewAsync(parse, cancellationToken);
        if (overview is null)
        {
            if (document is null)
            {
                return StageOutcome.Failed(new AiServiceFailure(ExceptionCodes.ResumeDocument.NotFound, IsTransient: false));
            }

            var read = await ReadOverviewAsync(document, cancellationToken);
            if (!read.Succeeded)
            {
                return StageOutcome.Failed(read.Failure!);
            }

            await SaveOverviewAsync(parse, document, read, cancellationToken);
            overview = new SavedOverview(read.ExtractedText!, read.ParsedResume!);
        }

        var history = await _resumeParsingProvider.ParseHistoryAsync(overview.ExtractedText, cancellationToken);
        if (!history.Succeeded)
        {
            return StageOutcome.Failed(history.Failure!);
        }

        var resume = overview.Resume with { Experiences = history.Experiences!, Education = history.Education! };
        return new StageOutcome(history.ModelName, history.PromptVersion, _resumeParseMapper.SerializeResult(resume), null);
    }

    /// <summary>The overview a previous attempt saved, with its text; <c>null</c> when the overview is still to be read.</summary>
    private async Task<SavedOverview?> LoadOverviewAsync(ResumeParse parse, CancellationToken cancellationToken)
    {
        if (!parse.HasOverview)
        {
            return null;
        }

        var resume = _resumeParseMapper.DeserializeResult(parse.ParsedResultJson);
        var extractedText = await _resumeDocumentManager.GetExtractedTextAsync(parse, cancellationToken);
        return resume is null || string.IsNullOrWhiteSpace(extractedText) ? null : new SavedOverview(extractedText, resume);
    }

    private async Task<ResumeParsingResult> ReadOverviewAsync(ResumeDocument document, CancellationToken cancellationToken)
    {
        var file = await _resumeDocumentManager.GetFileAsync(document, cancellationToken);
        await using (file.Content)
        {
            return await _resumeParsingProvider.ParseOverviewAsync(file.FileName, file.ContentType, file.Content, cancellationToken);
        }
    }

    private async Task SaveOverviewAsync(
        ResumeParse parse,
        ResumeDocument document,
        ResumeParsingResult overview,
        CancellationToken cancellationToken
    )
    {
        using var unitOfWork = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true);
        var blobName = await _resumeDocumentManager.SaveExtractedTextAsync(parse, overview.ExtractedText!, cancellationToken);
        parse.SaveOverview(blobName, _resumeParseMapper.SerializeResult(overview.ParsedResume!), overview.ModelName!, overview.PromptVersion!);
        await _resumeParseRepository.UpdateAsync(parse, autoSave: true, cancellationToken);
        await _localEventBus.PublishAsync(new WorkProgressedEto(
            parse.UserId, parse.TenantId, LiveEventKind.ResumeAnalysis, parse.ResumeDocumentId, document.FileName));
        await unitOfWork.CompleteAsync(cancellationToken);
    }

    private async Task FinishAsync(ResumeParse parse, ResumeDocument? document, StageOutcome outcome, CancellationToken cancellationToken)
    {
        using var unitOfWork = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true);
        if (outcome.Succeeded)
        {
            parse.Complete(parse.ExtractedTextBlobName, outcome.ParsedResultJson!, outcome.ModelName!, outcome.PromptVersion!, _clock.Now);
        }
        else if (outcome.Failure!.IsTransient)
        {
            parse.RetryOrFail(outcome.Failure.Code, _clock.Now);
        }
        else
        {
            parse.Fail(outcome.Failure.Code, _clock.Now);
        }

        await _resumeParseRepository.UpdateAsync(parse, autoSave: true, cancellationToken);
        await AnnounceIfFinishedAsync(parse, document, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
    }

    private async Task AnnounceIfFinishedAsync(ResumeParse parse, ResumeDocument? document, CancellationToken cancellationToken)
    {
        if (parse.Status is not (ResumeParseStatus.Completed or ResumeParseStatus.Failed))
        {
            return;
        }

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

    private async Task<ResumeDocument?> FindDocumentAsync(ResumeParse parse, CancellationToken cancellationToken)
    {
        using var unitOfWork = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: false);
        var document = await _resumeDocumentRepository.FindAsync(parse.ResumeDocumentId, cancellationToken: cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return document;
    }

    /// <summary>An answer that cannot be stored is an invalid response; any other unexpected error is retried.</summary>
    private async Task<StageOutcome> RunGuardedAsync(ResumeParse parse, Func<Task<StageOutcome>> parseAsync)
    {
        try
        {
            return await parseAsync();
        }
        catch (BusinessException)
        {
            return StageOutcome.Failed(LocalAiResponseClassifier.InvalidResponse);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            Logger.LogWarning(exception, "Resume parse {ResumeParseId} could not be processed.", parse.Id);
            return StageOutcome.Failed(LocalAiResponseClassifier.Unavailable);
        }
    }

    private sealed record SavedOverview(string ExtractedText, ParsedResumeDto Resume);

    private sealed record StageOutcome(string? ModelName, string? PromptVersion, string? ParsedResultJson, AiServiceFailure? Failure)
    {
        public bool Succeeded => Failure is null;

        public static StageOutcome Failed(AiServiceFailure failure) => new(null, null, null, failure);
    }
}
