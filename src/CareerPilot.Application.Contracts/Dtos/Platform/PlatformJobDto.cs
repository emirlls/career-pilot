using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Platform;

/// <param name="TenantName">The owning company; <c>null</c> for a job an individual saved for themselves.</param>
/// <param name="OwnerUserName">The individual who saved a personal job.</param>
public record PlatformJobDto(
    Guid Id,
    string Title,
    string CompanyName,
    Guid? TenantId,
    string? TenantName,
    Guid? OwnerUserId,
    string? OwnerUserName,
    JobStatus Status,
    string? Location,
    DateTime? PublishedAt,
    DateTime CreationTime
);
