using System;
using System.Collections.Generic;
using CareerPilot.Dtos.JobMatches;

namespace CareerPilot.Dtos.TalentPipeline;

/// <param name="IsCurrent">
/// <c>false</c> when the candidate's approved resume or the posting's requirements changed after scoring; scoring the
/// posting again replaces it.
/// </param>
/// <param name="Uncertainties">What limits the score, as in a candidate search (<c>SemanticUnavailable</c>, ...).</param>
public record CandidateFitScoreDto(
    Guid PipelineEntryId,
    Guid CandidateId,
    Guid JobId,
    Guid CandidateResumeId,
    int? OverallScore,
    bool SemanticMatchingUsed,
    DateTime ScoredAt,
    bool IsCurrent,
    JobMatchReportDto Match,
    IReadOnlyList<string> Uncertainties
);
