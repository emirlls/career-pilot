namespace CareerPilot.Dtos.IndividualProfiles;

/// <param name="StartDate">YYYY or YYYY-MM.</param>
/// <param name="EndDate">YYYY or YYYY-MM; empty while <paramref name="IsCurrent"/>.</param>
public record ProfileExperienceDto(string Company, string Title, string? StartDate, string? EndDate, bool IsCurrent, string? Description);
