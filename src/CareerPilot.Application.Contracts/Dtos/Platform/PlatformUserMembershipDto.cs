using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Platform;

public record PlatformUserMembershipDto(Guid TenantId, string? CompanyName, CompanyRole Role, DateTime JoinedAt);
