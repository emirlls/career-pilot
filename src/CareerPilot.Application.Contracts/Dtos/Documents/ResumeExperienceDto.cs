using System.Collections.Generic;

namespace CareerPilot.Dtos.Documents;

/// <param name="StartDate">YYYY or YYYY-MM.</param>
/// <param name="EndDate">YYYY or YYYY-MM; empty while <paramref name="IsCurrent"/>.</param>
public record ResumeExperienceDto(
    string? Company,
    string? Title,
    string? StartDate,
    string? EndDate,
    bool IsCurrent,
    string? Description,
    IReadOnlyList<string> Skills,
    string? Evidence
);
