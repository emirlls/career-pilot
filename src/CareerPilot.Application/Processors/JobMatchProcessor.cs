using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Entities.Matching;
using CareerPilot.Enums;
using CareerPilot.Matching;
using CareerPilot.Models.Matching;
using CareerPilot.Profiles.JobMatches;
using CareerPilot.Repositories.Matching;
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
/// Runs one queued match: splits the resume snapshot into passages, makes sure the passages and the job's skill
/// requirements have vectors (computing only the missing ones), finds the closest passage per requirement and
/// lets <see cref="JobMatchCalculator"/> explain the result. If the embedding model stays unavailable, the last
/// attempt still completes with the rule-based comparison and says so.
/// </summary>
public class JobMatchProcessor : ITransientDependency
{
    private readonly IJobMatchRepository _iJobMatchRepository;
    private readonly EmbeddingIndexer _embeddingIndexer;
    private readonly JobMatchCalculator _jobMatchCalculator;
    private readonly JobMatchMapper _jobMatchMapper;
    private readonly IDataFilter _iDataFilter;
    private readonly IUnitOfWorkManager _iUnitOfWorkManager;
    private readonly IClock _iClock;

    public ILogger<JobMatchProcessor> Logger { get; set; } = NullLogger<JobMatchProcessor>.Instance;

    public JobMatchProcessor(
        IJobMatchRepository jobMatchRepository,
        EmbeddingIndexer embeddingIndexer,
        JobMatchCalculator jobMatchCalculator,
        JobMatchMapper jobMatchMapper,
        IDataFilter dataFilter,
        IUnitOfWorkManager unitOfWorkManager,
        IClock clock
    )
    {
        _iJobMatchRepository = jobMatchRepository;
        _embeddingIndexer = embeddingIndexer;
        _jobMatchCalculator = jobMatchCalculator;
        _jobMatchMapper = jobMatchMapper;
        _iDataFilter = dataFilter;
        _iUnitOfWorkManager = unitOfWorkManager;
        _iClock = clock;
    }

    /// <returns><c>false</c> when no match was due.</returns>
    public async Task<bool> ProcessNextAsync(CancellationToken cancellationToken = default)
    {
        using (_iDataFilter.Disable<IMultiTenant>())
        {
            var match = await ClaimNextAsync(cancellationToken);
            if (match is null)
            {
                return false;
            }

            var outcome = await RunAsync(match, cancellationToken);
            using var unitOfWork = _iUnitOfWorkManager.Begin(requiresNew: true, isTransactional: true);
            if (outcome.Report is not null)
            {
                match.Complete(_jobMatchMapper.SerializeReport(outcome.Report), outcome.Report.OverallScore, outcome.EmbeddingModel, _iClock.Now);
            }
            else if (outcome.Failure!.IsTransient)
            {
                match.RetryOrFail(outcome.Failure.Code, _iClock.Now);
            }
            else
            {
                match.Fail(outcome.Failure.Code, _iClock.Now);
            }

            await _iJobMatchRepository.UpdateAsync(match, autoSave: true, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return true;
        }
    }

    private async Task<JobMatch?> ClaimNextAsync(CancellationToken cancellationToken)
    {
        using var unitOfWork = _iUnitOfWorkManager.Begin(requiresNew: true, isTransactional: true);
        var now = _iClock.Now;
        var staleBefore = now.AddMinutes(-JobMatchConstants.StaleProcessingMinutes);
        var match = await _iJobMatchRepository.FindNextDueAsync(now, staleBefore, cancellationToken);
        if (match is not null)
        {
            match.Start(now, staleBefore);
            await _iJobMatchRepository.UpdateAsync(match, autoSave: true, cancellationToken);
        }

        await unitOfWork.CompleteAsync(cancellationToken);
        return match;
    }

    private async Task<MatchOutcomeResult> RunAsync(JobMatch match, CancellationToken cancellationToken)
    {
        try
        {
            var input = _jobMatchMapper.DeserializeInput(match.InputJson);
            if (input?.Candidate is null || input.Job is null)
            {
                return MatchOutcomeResult.Failed(new AiServiceFailure(ExceptionCodes.JobMatch.InvalidInput, IsTransient: false));
            }

            var passages = MatchPassageBuilder.Build(input.Candidate);
            var semantic = await FindSemanticHitsAsync(match, input.Job, passages, cancellationToken);
            if (semantic.Failure is not null)
            {
                if (semantic.Failure.IsTransient && !match.IsLastAttempt)
                {
                    return MatchOutcomeResult.Failed(semantic.Failure);
                }

                // Out of attempts (or a broken answer): still give the user the explainable rule-based result.
                Logger.LogWarning("Job match {JobMatchId} completes without embeddings ({FailureCode}).", match.Id, semantic.Failure.Code);
            }

            var report = _jobMatchCalculator.Calculate(input, passages, semantic.Hits);
            return new MatchOutcomeResult(report, semantic.Hits is null ? null : semantic.ModelName, null);
        }
        catch (BusinessException)
        {
            return MatchOutcomeResult.Failed(new AiServiceFailure(ExceptionCodes.JobMatch.InvalidInput, IsTransient: false));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            Logger.LogWarning(exception, "Job match {JobMatchId} could not be processed.", match.Id);
            return MatchOutcomeResult.Failed(LocalAiResponseClassifier.Unavailable);
        }
    }

    /// <summary>The closest resume passage of every skill requirement; no hits when there is nothing to compare.</summary>
    private async Task<SemanticResult> FindSemanticHitsAsync(
        JobMatch match,
        MatchJob job,
        IReadOnlyList<MatchPassage> passages,
        CancellationToken cancellationToken
    )
    {
        var skills = job.RequiredSkills.Concat(job.PreferredSkills)
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Select(s => s.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToList();
        if (skills.Count == 0 || passages.Count == 0)
        {
            return new SemanticResult(null, null, null);
        }

        var model = await _embeddingIndexer.GetModelAsync(cancellationToken);
        if (!model.Succeeded)
        {
            return new SemanticResult(null, null, model.Failure);
        }

        var passageVectors = await _embeddingIndexer.EnsureAsync(
            new EmbeddingIndexer.EmbeddingScope(match.TenantId, match.UserId, EmbeddingSourceType.Resume, match.ResumeDocumentId),
            model,
            EmbeddingConstants.DocumentInputType,
            passages.ToDictionary(p => p.ContentHash, p => p.Text),
            cancellationToken);
        if (!passageVectors.Succeeded)
        {
            return new SemanticResult(null, null, passageVectors.Failure);
        }

        var queries = skills.ToDictionary(ContentHasher.Hash, s => s);
        var queryVectors = await _embeddingIndexer.EnsureAsync(
            new EmbeddingIndexer.EmbeddingScope(match.TenantId, match.UserId, EmbeddingSourceType.Job, match.JobId),
            model,
            EmbeddingConstants.QueryInputType,
            queries,
            cancellationToken);
        if (!queryVectors.Succeeded)
        {
            return new SemanticResult(null, null, queryVectors.Failure);
        }

        var indexedPassages = passages.Select(p => (p, passageVectors.Vectors![p.ContentHash])).ToList();
        var hits = new Dictionary<string, SemanticHit>();
        foreach (var (hash, skill) in queries)
        {
            var hit = SemanticSearch.FindBest(queryVectors.Vectors![hash], indexedPassages);
            if (hit is not null)
            {
                hits[skill] = hit;
            }
        }

        return new SemanticResult(hits, model.ModelName, null);
    }

    private sealed record SemanticResult(IReadOnlyDictionary<string, SemanticHit>? Hits, string? ModelName, AiServiceFailure? Failure);

    private sealed record MatchOutcomeResult(JobMatchReport? Report, string? EmbeddingModel, AiServiceFailure? Failure)
    {
        public static MatchOutcomeResult Failed(AiServiceFailure failure) => new(null, null, failure);
    }
}
