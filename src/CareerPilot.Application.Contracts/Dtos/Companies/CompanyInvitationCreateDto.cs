using CareerPilot.Enums;

namespace CareerPilot.Dtos.Companies;

/// <param name="ValidityHours">How long the invitation link can be used; defaults to 72 hours.</param>
public record CompanyInvitationCreateDto(string Email, CompanyRole Role, int? ValidityHours);
