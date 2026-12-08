using System;
using CareerPilot.Enums;
using Volo.Abp.Domain.Entities;

namespace CareerPilot.Entities.JobApplications;

public class JobApplicationStageHistory : Entity<Guid>
{
    public Guid JobApplicationId { get; private set; }
    public ApplicationStage Stage { get; private set; }
    public DateTime ChangedAt { get; private set; }
    public string? Note { get; private set; }

    protected JobApplicationStageHistory()
    {
    }

    internal JobApplicationStageHistory(Guid id, Guid jobApplicationId, ApplicationStage stage, DateTime changedAt, string? note)
        : base(id)
    {
        JobApplicationId = jobApplicationId;
        Stage = stage;
        ChangedAt = changedAt;
        Note = note;
    }
}
