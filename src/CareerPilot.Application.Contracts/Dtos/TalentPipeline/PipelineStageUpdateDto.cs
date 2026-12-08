using CareerPilot.Enums;

namespace CareerPilot.Dtos.TalentPipeline;

/// <summary>A person's decision to move the candidate; rejection is a stage like any other and is never automatic.</summary>
public record PipelineStageUpdateDto(PipelineStage Stage, string? Note);
