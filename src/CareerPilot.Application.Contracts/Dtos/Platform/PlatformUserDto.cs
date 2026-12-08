using System;

namespace CareerPilot.Dtos.Platform;

public record PlatformUserDto(
    Guid Id,
    string UserName,
    string? Email,
    string? Name,
    string? Surname,
    bool IsActive,
    bool EmailConfirmed,
    DateTime CreationTime
);
