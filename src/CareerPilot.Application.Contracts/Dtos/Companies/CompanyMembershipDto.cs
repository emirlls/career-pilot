using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Companies;

public record CompanyMembershipDto(Guid TenantId, CompanyRole Role, DateTime JoinedAt);
