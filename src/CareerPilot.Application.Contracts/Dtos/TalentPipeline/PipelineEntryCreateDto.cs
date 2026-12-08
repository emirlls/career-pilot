using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.TalentPipeline;

/// <param name="JobId">A position of the current company.</param>
public record PipelineEntryCreateDto(Guid CandidateId, Guid JobId, PipelineStage Stage = PipelineStage.Sourced, string? Note = null);
