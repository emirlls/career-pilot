using System;
using CareerPilot.Constants;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Talent;

/// <summary>
/// The stored AI comparison of a pipeline's candidate with the posting's requirements: one per pipeline entry, so a
/// company does not compute it again on every visit. It records what it was computed from (the approved resume, a
/// fingerprint of the requirements and the scoring version) and is replaced when one of them changes. Like every
/// match, it supports a person's review and is never a hiring decision.
/// </summary>
public class CandidateFitScore : CreationAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid PipelineEntryId { get; private set; }
    public Guid CandidateId { get; private set; }
    public Guid JobId { get; private set; }
    public Guid CandidateResumeId { get; private set; }
    public string CriteriaHash { get; private set; } = default!;
    public string ScoringVersion { get; private set; } = default!;
    public int? OverallScore { get; private set; }

    /// <summary><c>false</c> when the embedding model could not be used and skills were compared by name only.</summary>
    public bool SemanticMatchingUsed { get; private set; }

    public string ResultJson { get; private set; } = default!;
    public DateTime ScoredAt { get; private set; }

    protected CandidateFitScore()
    {
    }

    public CandidateFitScore(
        Guid id,
        Guid tenantId,
        PipelineEntry entry,
        Guid candidateResumeId,
        string criteriaHash,
        string scoringVersion,
        int? overallScore,
        bool semanticMatchingUsed,
        string resultJson,
        DateTime now
    ) : base(id)
    {
        TenantId = Check.NotDefaultOrNull<Guid>(tenantId, nameof(tenantId));
        PipelineEntryId = entry.Id;
        CandidateId = entry.CandidateId;
        JobId = entry.JobId;
        Rescore(candidateResumeId, criteriaHash, scoringVersion, overallScore, semanticMatchingUsed, resultJson, now);
    }

    /// <summary>Whether it was computed from this resume, these requirements and this scoring version.</summary>
    public bool IsCurrent(Guid candidateResumeId, string criteriaHash, string scoringVersion)
    {
        return CandidateResumeId == candidateResumeId && CriteriaHash == criteriaHash && ScoringVersion == scoringVersion;
    }

    /// <summary>
    /// A current score is kept, unless skills were compared by name only because the embedding model was not
    /// available: then the next request tries the comparison by meaning again.
    /// </summary>
    public bool CanBeReused(Guid candidateResumeId, string criteriaHash, string scoringVersion)
    {
        return SemanticMatchingUsed && IsCurrent(candidateResumeId, criteriaHash, scoringVersion);
    }

    public void Rescore(
        Guid candidateResumeId,
        string criteriaHash,
        string scoringVersion,
        int? overallScore,
        bool semanticMatchingUsed,
        string resultJson,
        DateTime now
    )
    {
        if (overallScore is < JobMatchConstants.MinScore or > JobMatchConstants.MaxScore)
        {
            throw new BusinessException(ExceptionCodes.JobMatch.InvalidInput);
        }

        CandidateResumeId = Check.NotDefaultOrNull<Guid>(candidateResumeId, nameof(candidateResumeId));
        CriteriaHash = Check.NotNullOrWhiteSpace(criteriaHash, nameof(criteriaHash), EmbeddingConstants.ContentHashLength);
        ScoringVersion = Check.NotNullOrWhiteSpace(scoringVersion, nameof(scoringVersion), JobMatchConstants.ScoringVersionMaxLength);
        OverallScore = overallScore;
        SemanticMatchingUsed = semanticMatchingUsed;
        ResultJson = Check.NotNullOrWhiteSpace(resultJson, nameof(resultJson), TalentConstants.FitScoreResultJsonMaxLength);
        ScoredAt = now;
    }
}
