using CareerPilot.Enums.Applications;
using Volo.Abp.Domain.Entities;

namespace CareerPilot.Entities.Applications;

public sealed class ApplicationStageHistory : Entity<Guid>
{
    public Guid ApplicationId { get; private set; }
    public ApplicationStage Stage { get; private set; }
    public DateTime ChangedAt { get; private set; }
    public string? Note { get; private set; }

    private ApplicationStageHistory() { }

    internal ApplicationStageHistory(Guid id, Guid applicationId, ApplicationStage stage, DateTime changedAt, string? note)
        : base(id)
    {
        ApplicationId = applicationId;
        Stage = stage;
        ChangedAt = changedAt;
        Note = note;
    }
}
