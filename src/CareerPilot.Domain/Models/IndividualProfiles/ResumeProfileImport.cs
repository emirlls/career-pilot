namespace CareerPilot.Models.IndividualProfiles;

/// <summary>What the user chose to take over from an approved resume parse.</summary>
public record ResumeProfileImport(string? FullName, string? Headline, string? Location, string? Summary, ProfileDetailsData Details);
