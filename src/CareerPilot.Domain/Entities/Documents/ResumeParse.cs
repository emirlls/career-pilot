using CareerPilot.Constants;
using CareerPilot.Enums.Documents;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Documents;

public sealed class ResumeParse : CreationAuditedAggregateRoot<Guid>, IMultiTenant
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
    public string ProfileAppliedFieldsJson { get; private set; } = "[]";

    private ResumeParse() { }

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

    public void Start(DateTime now, DateTime staleBefore)
    {
        var isDue = Status == ResumeParseStatus.Pending && NextAttemptAt <= now;
        var isStale = Status == ResumeParseStatus.Processing && StartedAt <= staleBefore;
        if (!isDue && !isStale)
        {
            throw new BusinessException(ExceptionCodes.ResumeParse.InvalidState);
        }

        AttemptCount++;
        Status = ResumeParseStatus.Processing;
        StartedAt = now;
        FailureCode = null;
    }

    public void Complete(string extractedTextBlobName, string parsedResultJson,
        string modelName, string promptVersion, DateTime completedAt)
    {
        EnsureProcessing();
        ExtractedTextBlobName = Check.NotNullOrWhiteSpace(extractedTextBlobName,
            nameof(extractedTextBlobName), 100);
        ParsedResultJson = Check.NotNullOrWhiteSpace(parsedResultJson, nameof(parsedResultJson), 128_000);
        ModelName = Check.NotNullOrWhiteSpace(modelName, nameof(modelName), 128);
        PromptVersion = Check.NotNullOrWhiteSpace(promptVersion, nameof(promptVersion), 64);
        Status = ResumeParseStatus.Completed;
        CompletedAt = completedAt;
    }

    public void UpdateDraft(string parsedResultJson)
    {
        if (Status != ResumeParseStatus.Completed)
        {
            throw new BusinessException(ExceptionCodes.ResumeParse.InvalidState);
        }

        ParsedResultJson = Check.NotNullOrWhiteSpace(parsedResultJson, nameof(parsedResultJson), 128_000);
    }

    public void Approve(DateTime approvedAt, IReadOnlyCollection<string> appliedProfileFields)
    {
        if (Status != ResumeParseStatus.Completed)
        {
            throw new BusinessException(ExceptionCodes.ResumeParse.InvalidState);
        }

        Status = ResumeParseStatus.Approved;
        CompletedAt = approvedAt;
        ProfileAppliedAt = appliedProfileFields.Count == 0 ? null : approvedAt;
        ProfileAppliedFieldsJson = System.Text.Json.JsonSerializer.Serialize(appliedProfileFields);
    }

    public void RetryOrFail(string failureCode, DateTime now)
    {
        EnsureProcessing();
        FailureCode = Check.NotNullOrWhiteSpace(failureCode, nameof(failureCode), 128);
        if (AttemptCount >= 3)
        {
            Status = ResumeParseStatus.Failed;
            CompletedAt = now;
            return;
        }

        var delayMinutes = Math.Pow(2, AttemptCount - 1);
        NextAttemptAt = now.AddMinutes(delayMinutes);
        StartedAt = null;
        Status = ResumeParseStatus.Pending;
    }

    public void Fail(string failureCode, DateTime completedAt)
    {
        EnsureProcessing();
        FailureCode = Check.NotNullOrWhiteSpace(failureCode, nameof(failureCode), 128);
        Status = ResumeParseStatus.Failed;
        CompletedAt = completedAt;
    }

    private void EnsureProcessing()
    {
        if (Status != ResumeParseStatus.Processing)
        {
            throw new BusinessException(ExceptionCodes.ResumeParse.InvalidState);
        }
    }
}
