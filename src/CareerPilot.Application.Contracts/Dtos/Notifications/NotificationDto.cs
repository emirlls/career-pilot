using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Notifications;

/// <param name="TenantId">The company whose page shows the result; null for personal work.</param>
public record NotificationDto(
    Guid Id,
    Guid? TenantId,
    LiveEventKind Kind,
    Guid SubjectId,
    string? Subject,
    bool Succeeded,
    string? FailureCode,
    bool IsRead,
    DateTime CreationTime
);
