using System;
using CareerPilot.Constants;
using CareerPilot.Enums;
using Volo.Abp;
using Volo.Abp.Domain.Entities;

namespace CareerPilot.Entities.Talent;

/// <summary>One move of a candidate in a position's pipeline: who moved them, where, when and why.</summary>
public class PipelineStageChange : Entity<Guid>
{
    public Guid PipelineEntryId { get; private set; }
    public PipelineStage Stage { get; private set; }
    public DateTime ChangedAt { get; private set; }
    public Guid ChangedByUserId { get; private set; }
    public string? Note { get; private set; }

    protected PipelineStageChange()
    {
    }

    internal PipelineStageChange(Guid id, Guid pipelineEntryId, PipelineStage stage, DateTime changedAt, Guid changedByUserId, string? note)
        : base(id)
    {
        if (!string.IsNullOrWhiteSpace(note) && note.Trim().Length > TalentConstants.StageNoteMaxLength)
        {
            throw new BusinessException(ExceptionCodes.Pipeline.InvalidInput);
        }

        PipelineEntryId = pipelineEntryId;
        Stage = stage;
        ChangedAt = changedAt;
        ChangedByUserId = Check.NotDefaultOrNull<Guid>(changedByUserId, nameof(changedByUserId));
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
    }
}
