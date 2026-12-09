using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.TalentPipeline;
using CareerPilot.Dtos.TalentSearch;
using CareerPilot.Entities.Jobs;
using CareerPilot.Entities.Talent;
using CareerPilot.Enums;
using CareerPilot.Models.Matching;
using CareerPilot.Permissions.Candidates;
using CareerPilot.Profiles.JobMatches;
using CareerPilot.Profiles.TalentPipeline;
using CareerPilot.Repositories.Jobs;
using CareerPilot.Repositories.Talent;
using CareerPilot.Talent;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;

namespace CareerPilot.Services.TalentPipeline;

/// <summary>
/// Scores a posting's pipeline with the same explainable comparison as the candidate search, and stores the result
/// per pipeline entry. A score is computed again only when what it was computed from changed: the candidate's
/// approved resume, the posting's requirements or the scoring version.
/// </summary>
[Authorize]
public class CandidateFitScoreAppService : CareerPilotAppService, ICandidateFitScoreAppService
{
    private readonly TalentContext _talentContext;
    private readonly IJobRepository _jobRepository;
    private readonly IPipelineEntryRepository _pipelineEntryRepository;
    private readonly ICandidateRepository _candidateRepository;
    private readonly ICandidateFitScoreRepository _candidateFitScoreRepository;
    private readonly TalentSearchEngine _talentSearchEngine;
    private readonly JobMatchMapper _jobMatchMapper;
    private readonly CandidateFitScoreMapper _candidateFitScoreMapper;

    public CandidateFitScoreAppService(
        TalentContext talentContext,
        IJobRepository jobRepository,
        IPipelineEntryRepository pipelineEntryRepository,
        ICandidateRepository candidateRepository,
        ICandidateFitScoreRepository candidateFitScoreRepository,
        TalentSearchEngine talentSearchEngine,
        JobMatchMapper jobMatchMapper,
        CandidateFitScoreMapper candidateFitScoreMapper
    )
    {
        _talentContext = talentContext;
        _jobRepository = jobRepository;
        _pipelineEntryRepository = pipelineEntryRepository;
        _candidateRepository = candidateRepository;
        _candidateFitScoreRepository = candidateFitScoreRepository;
        _talentSearchEngine = talentSearchEngine;
        _jobMatchMapper = jobMatchMapper;
        _candidateFitScoreMapper = candidateFitScoreMapper;
    }

    [Authorize(CandidatePermissions.Default)]
    public async Task<List<CandidateFitScoreDto>> GetListAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        await _talentContext.EnsureMemberAsync(cancellationToken);
        var job = await GetJobAsync(jobId, cancellationToken);
        var scores = await _candidateFitScoreRepository.GetListByJobAsync(job.Id, cancellationToken);
        var candidates = await GetCandidatesAsync(scores.Select(s => s.CandidateId).ToList(), cancellationToken);

        return ToDtos(scores, candidates, _jobMatchMapper.ToMatchJob(job));
    }

    [Authorize(CandidatePermissions.Search)]
    public async Task<List<CandidateFitScoreDto>> ScoreAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        var actor = await _talentContext.EnsureMemberAsync(cancellationToken);
        var job = await GetJobAsync(jobId, cancellationToken);
        var criteria = _jobMatchMapper.ToMatchJob(job);
        if (!criteria.HasRequirements)
        {
            throw new BusinessException(ExceptionCodes.TalentSearch.JobHasNoCriteria);
        }

        var criteriaHash = _candidateFitScoreMapper.HashCriteria(criteria);
        var entries = await _pipelineEntryRepository.GetListByJobAsync(job.Id, stage: null, cancellationToken);
        var candidates = await GetCandidatesAsync(entries.Select(e => e.CandidateId).ToList(), cancellationToken);
        var scores = (await _candidateFitScoreRepository.GetListByJobAsync(job.Id, cancellationToken)).ToDictionary(s => s.PipelineEntryId);

        var toScore = entries
            .Where(e => candidates.GetValueOrDefault(e.CandidateId)?.CurrentResumeId is { } resumeId
                        && scores.GetValueOrDefault(e.Id)?.CanBeReused(resumeId, criteriaHash, JobMatchConstants.ScoringVersion) != true)
            .ToList();
        if (toScore.Count > 0)
        {
            var outcome = await _talentSearchEngine.SearchAsync(
                actor.TenantId, toScore.Select(e => candidates[e.CandidateId]).ToList(), criteria, text: null, cancellationToken);
            var scored = await SaveAsync(actor.TenantId, toScore, outcome.Items, scores, criteriaHash, cancellationToken);

            // Only the number is recorded: the trail shows who scored, the scores stay with the pipeline.
            await _talentContext.AuditAsync(
                actor, candidateId: null, TalentAuditAction.Scored, job.Id, $"scored={scored}", cancellationToken);
        }

        return ToDtos(scores.Values.ToList(), candidates, criteria);
    }

    /// <returns>The number of scores saved; candidates whose resume is not approved get none.</returns>
    private async Task<int> SaveAsync(
        Guid tenantId,
        IReadOnlyList<PipelineEntry> entries,
        IReadOnlyList<TalentSearchItemDto> items,
        Dictionary<Guid, CandidateFitScore> scores,
        string criteriaHash,
        CancellationToken cancellationToken
    )
    {
        var byCandidate = items.Where(i => i.Match is not null && i.ResumeId is not null).ToDictionary(i => i.CandidateId);
        var saved = 0;
        foreach (var entry in entries)
        {
            if (!byCandidate.TryGetValue(entry.CandidateId, out var item))
            {
                continue;
            }

            var semantic = !item.Uncertainties.Contains(TalentConstants.Uncertainties.SemanticUnavailable)
                           && !item.Uncertainties.Contains(TalentConstants.Uncertainties.NotIndexed);
            var resultJson = _candidateFitScoreMapper.SerializeResult(item.Match!, item.Uncertainties);
            if (scores.TryGetValue(entry.Id, out var score))
            {
                score.Rescore(item.ResumeId!.Value, criteriaHash, JobMatchConstants.ScoringVersion, item.Match!.OverallMatch, semantic, resultJson, Clock.Now);
                await _candidateFitScoreRepository.UpdateAsync(score, autoSave: true, cancellationToken);
            }
            else
            {
                score = new CandidateFitScore(
                    GuidGenerator.Create(), tenantId, entry, item.ResumeId!.Value, criteriaHash, JobMatchConstants.ScoringVersion,
                    item.Match!.OverallMatch, semantic, resultJson, Clock.Now);
                scores[entry.Id] = await _candidateFitScoreRepository.InsertAsync(score, autoSave: true, cancellationToken);
            }

            saved++;
        }

        return saved;
    }

    private List<CandidateFitScoreDto> ToDtos(IReadOnlyList<CandidateFitScore> scores, IReadOnlyDictionary<Guid, Candidate> candidates, MatchJob criteria)
    {
        var criteriaHash = _candidateFitScoreMapper.HashCriteria(criteria);
        return scores
            .Select(s => _candidateFitScoreMapper.ToDto(
                s, candidates.GetValueOrDefault(s.CandidateId)?.CurrentResumeId is { } resumeId
                   && s.IsCurrent(resumeId, criteriaHash, JobMatchConstants.ScoringVersion)))
            .OrderByDescending(s => s.OverallScore ?? -1)
            .ToList();
    }

    private async Task<Dictionary<Guid, Candidate>> GetCandidatesAsync(IReadOnlyCollection<Guid> candidateIds, CancellationToken cancellationToken)
    {
        if (candidateIds.Count == 0)
        {
            return [];
        }

        var candidates = await _candidateRepository.GetSearchPoolAsync(
            includeArchived: true, tag: null, candidateIds, candidateIds.Count, cancellationToken);
        return candidates.ToDictionary(c => c.Id);
    }

    private async Task<Job> GetJobAsync(Guid jobId, CancellationToken cancellationToken)
    {
        return await _jobRepository.FindCompanyAsync(jobId, cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.Job.NotFound);
    }
}
