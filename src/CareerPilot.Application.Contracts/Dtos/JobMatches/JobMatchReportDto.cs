using System.Collections.Generic;

namespace CareerPilot.Dtos.JobMatches;

/// <summary>
/// Why the score is what it is. <see cref="Requirements"/> has every requirement with its outcome, evidence and
/// contribution; the name lists summarise them. Unknown requirements are not counted against the candidate, and
/// <see cref="Coverage"/> is the share of the total weight that could be evaluated.
/// </summary>
public record JobMatchReportDto(
    int? OverallMatch,
    double Coverage,
    string ScoringVersion,
    bool SemanticMatchingUsed,
    IReadOnlyList<string> MatchedSkills,
    IReadOnlyList<string> SemanticSkills,
    IReadOnlyList<string> RelatedSkills,
    IReadOnlyList<string> MissingSkills,
    IReadOnlyList<string> UnknownRequirements,
    IReadOnlyList<RequirementMatchDto> Requirements,
    MatchScoringSettingsDto Scoring
);
