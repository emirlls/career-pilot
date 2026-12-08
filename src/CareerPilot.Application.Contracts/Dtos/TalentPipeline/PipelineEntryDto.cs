using System;
using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.TalentPipeline;

/// <param name="History">Every stage with its actor and time, oldest first.</param>
public record PipelineEntryDto(
    Guid Id,
    Guid CandidateId,
    Guid JobId,
    PipelineStage Stage,
    IReadOnlyList<PipelineStageHistoryDto> History,
    DateTime CreationTime,
    DateTime? LastModificationTime
);
