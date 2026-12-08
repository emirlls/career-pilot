using System.Collections.Generic;

namespace CareerPilot.Models.Matching;

/// <summary>
/// The result of a match. <see cref="OverallScore"/> = 100 × Σ(weight × credit) / Σ(weight) over the requirements
/// that could be evaluated; unknown ones are listed but left out, and <see cref="Coverage"/> says how much of the
/// total weight was evaluable. <c>null</c> when nothing could be evaluated.
/// </summary>
public record JobMatchReport(
    int? OverallScore,
    double Coverage,
    string ScoringVersion,
    bool SemanticMatchingUsed,
    MatchScoringSettings Settings,
    IReadOnlyList<RequirementMatch> Requirements
);
