namespace CareerPilot.Dtos.Platform;

/// <summary>Creates a company tenant and invites its first owner.</summary>
public record PlatformCompanyCreateDto(string Name, string OwnerEmail, int? ValidityHours);
