using CareerPilot.Enums.Companies;

namespace CareerPilot.Dtos.Companies;

public sealed record CompanyMembershipDto(Guid TenantId, CompanyRole Role, DateTime JoinedAt);
