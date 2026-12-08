namespace CareerPilot.Models.IndividualProfiles;

public record ProfileExperienceData(string Company, string Title, string? StartDate, string? EndDate, bool IsCurrent, string? Description);
