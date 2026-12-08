using System;
using CareerPilot.Constants;
using CareerPilot.Enums;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Matching;

/// <summary>
/// An explainable comparison of one resume (its approved parse) with one job. The input is a snapshot taken when
/// the match was requested, without personal attributes, so the result can be reproduced and later edits do not
/// change it. The score is decision support for the user, never a hiring decision.
/// </summary>
public class JobMatch : CreationAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid UserId { get; private set; }
    public Guid JobId { get; private set; }
    public Guid ResumeDocumentId { get; private set; }
    public Guid ResumeParseId { get; private set; }
    public string InputJson { get; private set; } = default!;
    public JobMatchStatus Status { get; private set; }
    public int? OverallScore { get; private set; }
    public string? ResultJson { get; private set; }
    public string ScoringVersion { get; private set; } = default!;
    public string? EmbeddingModel { get; private set; }

    /// <summary><c>false</c> when the embedding model could not be used and only the rule-based comparison ran.</summary>
    public bool SemanticMatchingUsed { get; private set; }

    public string? FailureCode { get; private set; }
    public int AttemptCount { get; private set; }
    public DateTime NextAttemptAt { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    public bool IsLastAttempt => AttemptCount >= JobMatchConstants.MaxAttemptCount;

    protected JobMatch()
    {
    }

    public JobMatch(
        Guid id,
        Guid? tenantId,
        Guid userId,
        Guid jobId,
        Guid resumeDocumentId,
        Guid resumeParseId,
        string inputJson,
        DateTime now
    ) : base(id)
    {
        TenantId = tenantId;
        UserId = Check.NotDefaultOrNull<Guid>(userId, nameof(userId));
        JobId = Check.NotDefaultOrNull<Guid>(jobId, nameof(jobId));
        ResumeDocumentId = Check.NotDefaultOrNull<Guid>(resumeDocumentId, nameof(resumeDocumentId));
        ResumeParseId = Check.NotDefaultOrNull<Guid>(resumeParseId, nameof(resumeParseId));
        if (string.IsNullOrWhiteSpace(inputJson) || inputJson.Length > JobMatchConstants.InputJsonMaxLength)
        {
            throw new BusinessException(ExceptionCodes.JobMatch.InvalidInput);
        }

        InputJson = inputJson;
        ScoringVersion = JobMatchConstants.ScoringVersion;
        Status = JobMatchStatus.Pending;
        NextAttemptAt = now;
    }

    public bool CanStart(DateTime now, DateTime staleBefore)
    {
        var isDue = Status == JobMatchStatus.Pending && NextAttemptAt <= now;
        var isStale = Status == JobMatchStatus.Processing && StartedAt <= staleBefore;
        return isDue || isStale;
    }

    public void Start(DateTime now, DateTime staleBefore)
    {
        if (!CanStart(now, staleBefore))
        {
            throw new BusinessException(ExceptionCodes.JobMatch.InvalidState);
        }

        AttemptCount++;
        Status = JobMatchStatus.Processing;
        StartedAt = now;
        FailureCode = null;
    }

    public void Complete(string resultJson, int? overallScore, string? embeddingModel, DateTime completedAt)
    {
        EnsureProcessing();
        if (overallScore is < JobMatchConstants.MinScore or > JobMatchConstants.MaxScore)
        {
            throw new BusinessException(ExceptionCodes.JobMatch.InvalidInput);
        }

        ResultJson = Check.NotNullOrWhiteSpace(resultJson, nameof(resultJson), JobMatchConstants.ResultJsonMaxLength);
        OverallScore = overallScore;
        EmbeddingModel = Check.Length(embeddingModel, nameof(embeddingModel), JobMatchConstants.ModelNameMaxLength);
        SemanticMatchingUsed = embeddingModel is not null;
        Status = JobMatchStatus.Completed;
        CompletedAt = completedAt;
    }

    /// <summary>Schedules another attempt with exponential backoff, or fails once the attempts are used up.</summary>
    public void RetryOrFail(string failureCode, DateTime now)
    {
        EnsureProcessing();
        if (IsLastAttempt)
        {
            Fail(failureCode, now);
            return;
        }

        FailureCode = Check.NotNullOrWhiteSpace(failureCode, nameof(failureCode), JobMatchConstants.FailureCodeMaxLength);
        NextAttemptAt = now.AddMinutes(Math.Pow(2, AttemptCount - 1));
        StartedAt = null;
        Status = JobMatchStatus.Pending;
    }

    public void Fail(string failureCode, DateTime completedAt)
    {
        EnsureProcessing();
        FailureCode = Check.NotNullOrWhiteSpace(failureCode, nameof(failureCode), JobMatchConstants.FailureCodeMaxLength);
        Status = JobMatchStatus.Failed;
        CompletedAt = completedAt;
    }

    private void EnsureProcessing()
    {
        if (Status != JobMatchStatus.Processing)
        {
            throw new BusinessException(ExceptionCodes.JobMatch.InvalidState);
        }
    }
}
