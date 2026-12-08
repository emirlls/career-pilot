using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.TalentPipeline;

public record PipelineStageHistoryDto(PipelineStage Stage, DateTime ChangedAt, Guid ChangedByUserId, string? Note);
