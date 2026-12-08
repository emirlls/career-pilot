using System;
using System.Collections.Generic;
using CareerPilot.Dtos.JobMatches;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.TalentSearch;

/// <param name="ResumeId">The approved resume compared, when there is one.</param>
/// <param name="Match">The explainable comparison with the structured criteria; empty without an approved resume.</param>
/// <param name="Uncertainties">
/// Codes of what limits this result: <c>NoApprovedResume</c>, <c>NotIndexed</c>, <c>SemanticUnavailable</c>,
/// <c>UnknownRequirements</c>, <c>LowCoverage</c>, <c>LexicalOnly</c>.
/// </param>
public record TalentSearchItemDto(
    Guid CandidateId,
    string FullName,
    string? Headline,
    string? Location,
    IReadOnlyList<string> Tags,
    CandidateStatus Status,
    CandidateResumeAvailability ResumeAvailability,
    Guid? ResumeId,
    CandidateIndexStatus? IndexStatus,
    JobMatchReportDto? Match,
    TextRelevanceDto? TextRelevance,
    IReadOnlyList<string> Uncertainties
);
