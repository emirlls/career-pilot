namespace CareerPilot.Dtos.IndividualProfiles;

/// <param name="IssueDate">YYYY or YYYY-MM.</param>
public record ProfileCertificationDto(string Name, string? Issuer, string? IssueDate);
