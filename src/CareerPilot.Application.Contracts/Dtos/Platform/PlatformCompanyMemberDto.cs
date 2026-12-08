using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Platform;

public record PlatformCompanyMemberDto(
    Guid UserId,
    string? UserName,
    string? Email,
    string? FullName,
    CompanyRole Role,
    DateTime JoinedAt,
    bool IsActive
);
