using System;

namespace CareerPilot.Dtos.Companies;

/// <summary>Invites the first owner of a newly provisioned company tenant.</summary>
public record CompanyOwnerInvitationCreateDto(Guid TenantId, string Email, int? ValidityHours);
