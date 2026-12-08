using System;
using CareerPilot.Constants;
using CareerPilot.Enums;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.AiTasks;

/// <summary>
/// A request queued for the local model. The background worker claims it, runs the inference and records the
/// answer; transient runtime errors are retried with backoff before the task is marked failed.
/// </summary>
public class AiTask : CreationAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid UserId { get; private set; }
    public AiTaskKind Kind { get; private set; }

    /// <summary>The job a <see cref="AiTaskKind.JobRequirements"/> task reads; kept only as a reference.</summary>
    public Guid? JobId { get; private set; }

    public AiTaskStatus Status { get; private set; }
    public string InputJson { get; private set; } = default!;
    public string? Result { get; private set; }
    public string? ModelName { get; private set; }
    public string? FailureCode { get; private set; }
    public int AttemptCount { get; private set; }
    public DateTime NextAttemptAt { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    public bool IsLastAttempt => AttemptCount >= AiTaskConstants.MaxAttemptCount;

    protected AiTask()
    {
    }

    public AiTask(Guid id, Guid userId, Guid? tenantId, AiTaskKind kind, string inputJson, DateTime now, Guid? jobId = null)
        : base(id)
    {
        if (!Enum.IsDefined(kind) || (kind == AiTaskKind.JobRequirements) != jobId.HasValue)
        {
            throw new BusinessException(ExceptionCodes.AiTask.InvalidInput);
        }

        UserId = Check.NotDefaultOrNull<Guid>(userId, nameof(userId));
        TenantId = tenantId;
        Kind = kind;
        JobId = jobId;
        InputJson = Check.NotNullOrWhiteSpace(inputJson, nameof(inputJson), AiTaskConstants.InputJsonMaxLength);
        Status = AiTaskStatus.Pending;
        NextAttemptAt = now;
    }

    public bool CanStart(DateTime now, DateTime staleBefore)
    {
        var isDue = Status == AiTaskStatus.Pending && NextAttemptAt <= now;
        var isStale = Status == AiTaskStatus.Processing && StartedAt <= staleBefore;
        return isDue || isStale;
    }

    public void Start(DateTime now, DateTime staleBefore)
    {
        if (!CanStart(now, staleBefore))
        {
            throw new BusinessException(ExceptionCodes.AiTask.InvalidState);
        }

        AttemptCount++;
        Status = AiTaskStatus.Processing;
        StartedAt = now;
        FailureCode = null;
    }

    public void Complete(string result, string modelName, DateTime completedAt)
    {
        EnsureProcessing();
        Result = Check.NotNullOrWhiteSpace(result, nameof(result), AiTaskConstants.ResultMaxLength);
        ModelName = Check.NotNullOrWhiteSpace(modelName, nameof(modelName), AiTaskConstants.ModelNameMaxLength);
        Status = AiTaskStatus.Completed;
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

        FailureCode = Check.NotNullOrWhiteSpace(failureCode, nameof(failureCode), AiTaskConstants.FailureCodeMaxLength);
        NextAttemptAt = now.AddMinutes(Math.Pow(2, AttemptCount - 1));
        StartedAt = null;
        Status = AiTaskStatus.Pending;
    }

    public void Fail(string failureCode, DateTime completedAt)
    {
        EnsureProcessing();
        FailureCode = Check.NotNullOrWhiteSpace(failureCode, nameof(failureCode), AiTaskConstants.FailureCodeMaxLength);
        Status = AiTaskStatus.Failed;
        CompletedAt = completedAt;
    }

    private void EnsureProcessing()
    {
        if (Status != AiTaskStatus.Processing)
        {
            throw new BusinessException(ExceptionCodes.AiTask.InvalidState);
        }
    }
}
