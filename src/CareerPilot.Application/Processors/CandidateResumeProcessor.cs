using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Entities.Talent;
using CareerPilot.Enums;
using CareerPilot.LiveUpdates;
using CareerPilot.Managers.Talent;
using CareerPilot.Profiles.Candidates;
using CareerPilot.Repositories.Talent;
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
/// Analyses one queued company resume copy with the local AI service, outside any transaction, and stores the draft
/// for a recruiter to review. The file and the extracted text are read and written in the company's own blob space.
/// </summary>
public class CandidateResumeProcessor : ITransientDependency
{
    private readonly ICandidateResumeRepository _candidateResumeRepository;
    private readonly IResumeParsingProvider _resumeParsingProvider;
    private readonly CandidateManager _candidateManager;
    private readonly CandidateMapper _candidateMapper;
    private readonly IDataFilter _dataFilter;
    private readonly ICurrentTenant _currentTenant;
    private readonly IUnitOfWorkManager _unitOfWorkManager;
    private readonly IClock _clock;
    private readonly ILocalEventBus _localEventBus;
    private readonly LocalModelGate _localModelGate;

    public ILogger<CandidateResumeProcessor> Logger { get; set; } = NullLogger<CandidateResumeProcessor>.Instance;

    public CandidateResumeProcessor(
        ICandidateResumeRepository candidateResumeRepository,
        IResumeParsingProvider resumeParsingProvider,
        CandidateManager candidateManager,
        CandidateMapper candidateMapper,
        IDataFilter dataFilter,
        ICurrentTenant currentTenant,
        IUnitOfWorkManager unitOfWorkManager,
        IClock clock,
        LocalModelGate localModelGate,
        ILocalEventBus localEventBus
    )
    {
        _candidateResumeRepository = candidateResumeRepository;
        _resumeParsingProvider = resumeParsingProvider;
        _candidateManager = candidateManager;
        _candidateMapper = candidateMapper;
        _dataFilter = dataFilter;
        _currentTenant = currentTenant;
        _unitOfWorkManager = unitOfWorkManager;
        _clock = clock;
        _localEventBus = localEventBus;
        _localModelGate = localModelGate;
    }

    /// <returns><c>false</c> when no resume was due.</returns>
    public async Task<bool> ProcessNextAsync(CancellationToken cancellationToken = default)
    {
        // The item is claimed only once the model is free, so a queued item stays pending.
        await using var slot = await _localModelGate.EnterAsync(LocalModelPriority.Background, cancellationToken);
        CandidateResume? resume;
        using (_dataFilter.Disable<IMultiTenant>())
        {
            resume = await ClaimNextAsync(cancellationToken);
        }

        if (resume is null)
        {
            return false;
        }

        using (_currentTenant.Change(resume.TenantId))
        {
            var result = await ParseAsync(resume, cancellationToken);
            using var unitOfWork = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true);

            // Erased while the model was reading it: nothing of it may be stored again.
            var current = await _candidateResumeRepository.FindAsync(resume.Id, cancellationToken: cancellationToken);
            if (current is null)
            {
                await unitOfWork.CompleteAsync(cancellationToken);
                return true;
            }

            if (result.Succeeded)
            {
                var blobName = await _candidateManager.SaveExtractedTextAsync(current, result.ExtractedText!, cancellationToken);
                current.CompleteParse(blobName, result.ParsedResultJson!, result.ModelName!, result.PromptVersion!, _clock.Now);
            }
            else if (result.Failure!.IsTransient)
            {
                current.RetryOrFailParse(result.Failure.Code, _clock.Now);
            }
            else
            {
                current.FailParse(result.Failure.Code, _clock.Now);
            }

            await _candidateResumeRepository.UpdateAsync(current, autoSave: true, cancellationToken);
            await AnnounceIfFinishedAsync(current);
            await unitOfWork.CompleteAsync(cancellationToken);
            return true;
        }
    }

    private async Task AnnounceIfFinishedAsync(CandidateResume resume)
    {
        if (resume.ParseStatus is not (ResumeParseStatus.Completed or ResumeParseStatus.Failed))
        {
            return;
        }

        await _localEventBus.PublishAsync(new WorkFinishedEto(
            resume.UploadedByUserId, resume.TenantId, LiveEventKind.CandidateResume, resume.CandidateId, resume.FileName,
            resume.ParseStatus == ResumeParseStatus.Completed, resume.FailureCode));
    }

    private async Task<CandidateResume?> ClaimNextAsync(CancellationToken cancellationToken)
    {
        using var unitOfWork = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true);
        var now = _clock.Now;
        var staleBefore = now.AddMinutes(-TalentConstants.StaleProcessingMinutes);
        var resume = await _candidateResumeRepository.FindNextParseDueAsync(now, staleBefore, cancellationToken);
        if (resume is not null)
        {
            resume.StartParse(now, staleBefore);
            await _candidateResumeRepository.UpdateAsync(resume, autoSave: true, cancellationToken);
        }

        await unitOfWork.CompleteAsync(cancellationToken);
        return resume;
    }

    private async Task<ParseOutcome> ParseAsync(CandidateResume resume, CancellationToken cancellationToken)
    {
        try
        {
            var file = await _candidateManager.GetFileAsync(resume, cancellationToken);
            ResumeParsingResult result;
            await using (file.Content)
            {
                result = await _resumeParsingProvider.ParseAsync(file.FileName, file.ContentType, file.Content, cancellationToken);
            }

            return result.Succeeded
                ? new ParseOutcome(result.ModelName, result.PromptVersion, result.ExtractedText, _candidateMapper.SerializeResult(result.ParsedResume!), null)
                : ParseOutcome.Failed(result.Failure!);
        }
        catch (BusinessException)
        {
            return ParseOutcome.Failed(LocalAiResponseClassifier.InvalidResponse);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            Logger.LogWarning(exception, "Candidate resume {CandidateResumeId} could not be analysed.", resume.Id);
            return ParseOutcome.Failed(LocalAiResponseClassifier.Unavailable);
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
