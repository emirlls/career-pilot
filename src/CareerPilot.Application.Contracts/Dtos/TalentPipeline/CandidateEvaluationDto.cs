using System;
using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.TalentPipeline;

public record CandidateEvaluationDto(
    Guid Id,
    Guid PipelineEntryId,
    Guid CandidateId,
    Guid JobId,
    Guid EvaluatorUserId,
    EvaluationRecommendation Recommendation,
    string Summary,
    IReadOnlyList<EvaluationCriterionDto> Criteria,
    DateTime CreationTime,
    DateTime? LastModificationTime
);
