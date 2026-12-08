using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Platform;

public record PlatformCandidateDto(
    Guid Id,
    Guid TenantId,
    string? TenantName,
    string FullName,
    string? Email,
    string? Headline,
    CandidateStatus Status,
    DateTime CreationTime
);
