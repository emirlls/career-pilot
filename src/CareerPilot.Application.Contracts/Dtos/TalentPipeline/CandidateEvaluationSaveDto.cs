using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.TalentPipeline;

/// <summary>The caller's own evaluation; saving again replaces it. It never changes the candidate's stage.</summary>
public record CandidateEvaluationSaveDto(
    EvaluationRecommendation Recommendation,
    string Summary,
    IReadOnlyList<EvaluationCriterionDto>? Criteria
);
