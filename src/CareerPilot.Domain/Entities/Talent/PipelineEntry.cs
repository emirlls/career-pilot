using System;
using System.Collections.Generic;
using CareerPilot.Constants;
using CareerPilot.Enums;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Talent;

/// <summary>
/// A candidate considered for one company position. Every stage, rejection included, is set by a person and kept
/// in the history with its actor; nothing in matching or search moves a candidate.
/// </summary>
public class PipelineEntry : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid CandidateId { get; private set; }
    public Guid JobId { get; private set; }
    public PipelineStage Stage { get; private set; }
    public virtual ICollection<PipelineStageChange> StageChanges { get; protected set; } = new List<PipelineStageChange>();

    protected PipelineEntry()
    {
    }

    public PipelineEntry(
        Guid id,
        Guid firstChangeId,
        Guid tenantId,
        Guid candidateId,
        Guid jobId,
        PipelineStage stage,
        Guid actorUserId,
        DateTime now,
        string? note
    ) : base(id)
    {
        TenantId = Check.NotDefaultOrNull<Guid>(tenantId, nameof(tenantId));
        CandidateId = Check.NotDefaultOrNull<Guid>(candidateId, nameof(candidateId));
        JobId = Check.NotDefaultOrNull<Guid>(jobId, nameof(jobId));
        Stage = EnsureDefined(stage);
        StageChanges.Add(new PipelineStageChange(firstChangeId, id, stage, now, actorUserId, note));
    }

    public PipelineStageChange ChangeStage(Guid changeId, PipelineStage stage, Guid actorUserId, DateTime now, string? note)
    {
        if (EnsureDefined(stage) == Stage)
        {
            throw new BusinessException(ExceptionCodes.Pipeline.InvalidStage);
        }

        var change = new PipelineStageChange(changeId, Id, stage, now, actorUserId, note);
        StageChanges.Add(change);
        Stage = stage;
        return change;
    }

    private static PipelineStage EnsureDefined(PipelineStage stage)
    {
        return Enum.IsDefined(stage) ? stage : throw new BusinessException(ExceptionCodes.Pipeline.InvalidInput);
    }
}
