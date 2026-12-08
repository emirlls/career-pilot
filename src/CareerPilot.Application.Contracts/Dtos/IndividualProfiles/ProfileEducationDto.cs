namespace CareerPilot.Dtos.IndividualProfiles;

/// <param name="StartDate">YYYY or YYYY-MM.</param>
/// <param name="EndDate">YYYY or YYYY-MM.</param>
public record ProfileEducationDto(string Institution, string? Degree, string? Field, string? StartDate, string? EndDate);
