using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Entities.Talent;
using CareerPilot.Enums;
using CareerPilot.Matching;
using CareerPilot.Profiles.Candidates;
using CareerPilot.Profiles.JobMatches;
using CareerPilot.Repositories.Matching;
using CareerPilot.Repositories.Talent;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Timing;
using Volo.Abp.Uow;

namespace CareerPilot.Processors;

/// <summary>
/// Gives an approved candidate resume the passage vectors search compares by meaning. The vectors belong to the
/// company tenant and to the candidate record, so erasing the candidate removes them. A version replaced by a newer
/// approved one before it was indexed is skipped.
/// </summary>
public class CandidateIndexProcessor : ITransientDependency
{
    private readonly ICandidateResumeRepository _candidateResumeRepository;
    private readonly ICandidateRepository _candidateRepository;
    private readonly ITextEmbeddingRepository _textEmbeddingRepository;
    private readonly EmbeddingIndexer _embeddingIndexer;
    private readonly CandidateMapper _candidateMapper;
    private readonly JobMatchMapper _jobMatchMapper;
    private readonly IDataFilter _dataFilter;
    private readonly IUnitOfWorkManager _unitOfWorkManager;
    private readonly IClock _clock;

    public ILogger<CandidateIndexProcessor> Logger { get; set; } = NullLogger<CandidateIndexProcessor>.Instance;

    public CandidateIndexProcessor(
        ICandidateResumeRepository candidateResumeRepository,
        ICandidateRepository candidateRepository,
        ITextEmbeddingRepository textEmbeddingRepository,
        EmbeddingIndexer embeddingIndexer,
        CandidateMapper candidateMapper,
        JobMatchMapper jobMatchMapper,
        IDataFilter dataFilter,
        IUnitOfWorkManager unitOfWorkManager,
        IClock clock
    )
    {
        _candidateResumeRepository = candidateResumeRepository;
        _candidateRepository = candidateRepository;
        _textEmbeddingRepository = textEmbeddingRepository;
        _embeddingIndexer = embeddingIndexer;
        _candidateMapper = candidateMapper;
        _jobMatchMapper = jobMatchMapper;
        _dataFilter = dataFilter;
        _unitOfWorkManager = unitOfWorkManager;
        _clock = clock;
    }

    /// <returns><c>false</c> when no resume was due.</returns>
    public async Task<bool> ProcessNextAsync(CancellationToken cancellationToken = default)
    {
        using (_dataFilter.Disable<IMultiTenant>())
        {
            var resume = await ClaimNextAsync(cancellationToken);
            if (resume is null)
            {
                return false;
            }

            var outcome = await IndexAsync(resume, cancellationToken);
            using var unitOfWork = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true);
            var current = await _candidateResumeRepository.FindAsync(resume.Id, cancellationToken: cancellationToken);
            if (current is null)
            {
                // Erased while it was being indexed: the vectors just stored go too.
                await _textEmbeddingRepository.DeleteBySourceAsync(EmbeddingSourceType.CandidateResume, resume.Id, cancellationToken);
            }
            else if (outcome.ModelName is not null)
            {
                current.CompleteIndex(outcome.ModelName, _clock.Now);
            }
            else if (outcome.Failure!.IsTransient)
            {
                current.RetryOrFailIndex(outcome.Failure.Code, _clock.Now);
            }
            else
            {
                current.FailIndex(outcome.Failure.Code);
            }

            if (current is not null)
            {
                await _candidateResumeRepository.UpdateAsync(current, autoSave: true, cancellationToken);
            }

            await unitOfWork.CompleteAsync(cancellationToken);
            return true;
        }
    }

    private async Task<CandidateResume?> ClaimNextAsync(CancellationToken cancellationToken)
    {
        using var unitOfWork = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true);
        var now = _clock.Now;
        var staleBefore = now.AddMinutes(-TalentConstants.StaleProcessingMinutes);
        var resume = await _candidateResumeRepository.FindNextIndexDueAsync(now, staleBefore, cancellationToken);
        if (resume is not null)
        {
            resume.StartIndex(now, staleBefore);
            await _candidateResumeRepository.UpdateAsync(resume, autoSave: true, cancellationToken);
        }

        await unitOfWork.CompleteAsync(cancellationToken);
        return resume;
    }

    private async Task<IndexOutcome> IndexAsync(CandidateResume resume, CancellationToken cancellationToken)
    {
        try
        {
            Candidate? candidate;
            using (var unitOfWork = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: false))
            {
                candidate = await _candidateRepository.FindAsync(resume.CandidateId, cancellationToken: cancellationToken);
                await unitOfWork.CompleteAsync(cancellationToken);
            }

            if (candidate is null || candidate.CurrentResumeId != resume.Id)
            {
                return IndexOutcome.Failed(new AiServiceFailure(TalentConstants.SupersededFailureCode, IsTransient: false));
            }

            var parsed = _candidateMapper.DeserializeResult(resume.ParsedResultJson);
            if (parsed is null)
            {
                return IndexOutcome.Failed(new AiServiceFailure(ExceptionCodes.CandidateResume.InvalidDraft, IsTransient: false));
            }

            var passages = MatchPassageBuilder.Build(_jobMatchMapper.ToCandidate(parsed, profile: null));
            var model = await _embeddingIndexer.GetModelAsync(cancellationToken);
            if (!model.Succeeded)
            {
                return IndexOutcome.Failed(model.Failure!);
            }

            var vectors = await _embeddingIndexer.EnsureAsync(
                new EmbeddingIndexer.EmbeddingScope(resume.TenantId, resume.CandidateId, EmbeddingSourceType.CandidateResume, resume.Id),
                model,
                EmbeddingConstants.DocumentInputType,
                passages.ToDictionary(p => p.ContentHash, p => p.Text),
                cancellationToken);

            return vectors.Succeeded ? new IndexOutcome(model.ModelName, null) : IndexOutcome.Failed(vectors.Failure!);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            Logger.LogWarning(exception, "Candidate resume {CandidateResumeId} could not be indexed.", resume.Id);
            return IndexOutcome.Failed(LocalAiResponseClassifier.Unavailable);
        }
    }

    private sealed record IndexOutcome(string? ModelName, AiServiceFailure? Failure)
    {
        public static IndexOutcome Failed(AiServiceFailure failure) => new(null, failure);
    }
}
