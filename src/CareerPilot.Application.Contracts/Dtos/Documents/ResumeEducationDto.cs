namespace CareerPilot.Dtos.Documents;

/// <param name="StartDate">YYYY or YYYY-MM.</param>
/// <param name="EndDate">YYYY or YYYY-MM.</param>
public record ResumeEducationDto(
    string? Institution,
    string? Degree,
    string? Field,
    string? StartDate,
    string? EndDate,
    string? Evidence
);
