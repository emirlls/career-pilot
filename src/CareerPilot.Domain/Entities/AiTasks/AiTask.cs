using CareerPilot.Constants;
using CareerPilot.Enums.AiTasks;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.AiTasks;

public sealed class AiTask : CreationAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid UserId { get; private set; }
    public AiTaskStatus Status { get; private set; }
    public string InputJson { get; private set; } = string.Empty;
    public string? Result { get; private set; }
    public string? ModelName { get; private set; }
    public string? FailureCode { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    private AiTask() { }

    public AiTask(Guid id, Guid userId, Guid? tenantId, string inputJson) : base(id)
    {
        UserId = Check.NotDefaultOrNull<Guid>(userId, nameof(userId));
        TenantId = tenantId;
        InputJson = Check.NotNullOrWhiteSpace(inputJson, nameof(inputJson), 32768);
        Status = AiTaskStatus.Pending;
    }

    public void Start(DateTime startedAt)
    {
        if (Status != AiTaskStatus.Pending &&
            !(Status == AiTaskStatus.Processing && StartedAt < startedAt.AddMinutes(-30)))
        {
            throw new BusinessException(ExceptionCodes.AiTask.InvalidState);
        }

        Status = AiTaskStatus.Processing;
        StartedAt = startedAt;
    }

    public void Complete(string result, string modelName, DateTime completedAt)
    {
        EnsureProcessing();
        Result = Check.NotNullOrWhiteSpace(result, nameof(result), 32000);
        ModelName = Check.NotNullOrWhiteSpace(modelName, nameof(modelName), 128);
        Status = AiTaskStatus.Completed;
        CompletedAt = completedAt;
    }

    public void Fail(string failureCode, DateTime completedAt)
    {
        EnsureProcessing();
        FailureCode = Check.NotNullOrWhiteSpace(failureCode, nameof(failureCode), 128);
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
