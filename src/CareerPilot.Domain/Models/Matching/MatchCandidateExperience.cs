using System.Collections.Generic;

namespace CareerPilot.Models.Matching;

/// <param name="StartDate">YYYY or YYYY-MM.</param>
/// <param name="EndDate">YYYY or YYYY-MM; empty while <paramref name="IsCurrent"/>.</param>
public record MatchCandidateExperience(
    string? Title,
    string? Company,
    string? StartDate,
    string? EndDate,
    bool IsCurrent,
    string? Description,
    IReadOnlyList<string> Skills
);
