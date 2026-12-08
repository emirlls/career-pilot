using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Platform;

public record PlatformJobApplicationDto(
    Guid Id,
    string Position,
    string CompanyName,
    ApplicationStage Stage,
    DateTime? AppliedAt,
    DateTime CreationTime
);
