using CareerPilot.Dtos.Companies;

namespace CareerPilot.Dtos.Platform;

/// <param name="OwnerInvitation">Carries the invitation token, returned only this once.</param>
public record PlatformCompanyCreatedDto(PlatformCompanyDto Company, CompanyInvitationDto OwnerInvitation);
