using System;
using System.Collections.Generic;
using System.Text.Json;
using CareerPilot.Constants;
using CareerPilot.Enums;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Documents;

/// <summary>
/// One versioned AI parse of a <see cref="ResumeDocument"/>. The extracted text and the structured result are kept
/// apart from the original file; the result only becomes profile data after the user reviews and approves it.
/// </summary>
public class ResumeParse : CreationAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid ResumeDocumentId { get; private set; }
    public Guid UserId { get; private set; }
    public int Version { get; private set; }
    public ResumeParseStatus Status { get; private set; }
    public string ExtractedTextBlobName { get; private set; } = string.Empty;
    public string? ParsedResultJson { get; private set; }
    public string? ModelName { get; private set; }
    public string? PromptVersion { get; private set; }
    public string? FailureCode { get; private set; }
    public int AttemptCount { get; private set; }
    public DateTime NextAttemptAt { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public DateTime? ProfileAppliedAt { get; private set; }
    public string ProfileAppliedFieldsJson { get; private set; } = ResumeParseConstants.EmptyJsonArray;

    protected ResumeParse()
    {
    }

    public ResumeParse(Guid id, Guid resumeDocumentId, Guid userId, int version, DateTime now) : base(id)
    {
        ResumeDocumentId = Check.NotDefaultOrNull<Guid>(resumeDocumentId, nameof(resumeDocumentId));
        UserId = Check.NotDefaultOrNull<Guid>(userId, nameof(userId));
        if (version <= 0)
        {
            throw new BusinessException(ExceptionCodes.ResumeParse.InvalidState);
        }

        Version = version;
        Status = ResumeParseStatus.Pending;
        NextAttemptAt = now;
    }

    public bool CanStart(DateTime now, DateTime staleBefore)
    {
        var isDue = Status == ResumeParseStatus.Pending && NextAttemptAt <= now;
        var isStale = Status == ResumeParseStatus.Processing && StartedAt <= staleBefore;
        return isDue || isStale;
    }

    public void Start(DateTime now, DateTime staleBefore)
    {
        if (!CanStart(now, staleBefore))
        {
            throw new BusinessException(ExceptionCodes.ResumeParse.InvalidState);
        }

        AttemptCount++;
        Status = ResumeParseStatus.Processing;
        StartedAt = now;
        FailureCode = null;
    }

    /// <summary>
    /// <c>true</c> once the first stage (name, headline, skills, languages) is saved: the user sees it while the work
    /// history is still being read, and a retry reads only the history again.
    /// </summary>
    public bool HasOverview => !string.IsNullOrWhiteSpace(ExtractedTextBlobName) && ParsedResultJson is not null;

    /// <summary>Saves the first stage of the result; the parse stays in progress and cannot be approved yet.</summary>
    public void SaveOverview(string extractedTextBlobName, string parsedResultJson, string modelName, string promptVersion)
    {
        EnsureProcessing();
        SetResult(extractedTextBlobName, parsedResultJson, modelName, promptVersion);
    }

    public void Complete(
        string extractedTextBlobName,
        string parsedResultJson,
        string modelName,
        string promptVersion,
        DateTime completedAt
    )
    {
        EnsureProcessing();
        SetResult(extractedTextBlobName, parsedResultJson, modelName, promptVersion);
        Status = ResumeParseStatus.Completed;
        CompletedAt = completedAt;
    }

    public void UpdateDraft(string parsedResultJson)
    {
        EnsureCompleted();
        if (parsedResultJson.Length > ResumeParseConstants.ParsedResultJsonMaxLength)
        {
            throw new BusinessException(ExceptionCodes.ResumeParse.InvalidDraft);
        }

        ParsedResultJson = Check.NotNullOrWhiteSpace(parsedResultJson, nameof(parsedResultJson));
    }

    public void Approve(DateTime approvedAt, IReadOnlyCollection<string> appliedProfileFields)
    {
        EnsureCompleted();
        Status = ResumeParseStatus.Approved;
        CompletedAt = approvedAt;
        ProfileAppliedAt = appliedProfileFields.Count == 0 ? null : approvedAt;
        ProfileAppliedFieldsJson = JsonSerializer.Serialize(appliedProfileFields);
    }

    /// <summary>Schedules another attempt with exponential backoff, or fails once the attempts are used up.</summary>
    public void RetryOrFail(string failureCode, DateTime now)
    {
        EnsureProcessing();
        if (AttemptCount >= ResumeParseConstants.MaxAttemptCount)
        {
            Fail(failureCode, now);
            return;
        }

        FailureCode = Check.NotNullOrWhiteSpace(failureCode, nameof(failureCode), ResumeParseConstants.FailureCodeMaxLength);
        NextAttemptAt = now.AddMinutes(Math.Pow(2, AttemptCount - 1));
        StartedAt = null;
        Status = ResumeParseStatus.Pending;
    }

    public void Fail(string failureCode, DateTime completedAt)
    {
        EnsureProcessing();
        FailureCode = Check.NotNullOrWhiteSpace(failureCode, nameof(failureCode), ResumeParseConstants.FailureCodeMaxLength);
        Status = ResumeParseStatus.Failed;
        CompletedAt = completedAt;
    }

    private void SetResult(string extractedTextBlobName, string parsedResultJson, string modelName, string promptVersion)
    {
        ExtractedTextBlobName = Check.NotNullOrWhiteSpace(
            extractedTextBlobName, nameof(extractedTextBlobName), ResumeParseConstants.ExtractedTextBlobNameMaxLength);
        ParsedResultJson = Check.NotNullOrWhiteSpace(
            parsedResultJson, nameof(parsedResultJson), ResumeParseConstants.ParsedResultJsonMaxLength);
        ModelName = Check.NotNullOrWhiteSpace(modelName, nameof(modelName), ResumeParseConstants.ModelNameMaxLength);
        PromptVersion = Check.NotNullOrWhiteSpace(promptVersion, nameof(promptVersion), ResumeParseConstants.PromptVersionMaxLength);
    }

    private void EnsureCompleted()
    {
        if (Status != ResumeParseStatus.Completed)
        {
            throw new BusinessException(ExceptionCodes.ResumeParse.InvalidState);
        }
    }

    private void EnsureProcessing()
    {
        if (Status != ResumeParseStatus.Processing)
        {
            throw new BusinessException(ExceptionCodes.ResumeParse.InvalidState);
        }
    }
}
