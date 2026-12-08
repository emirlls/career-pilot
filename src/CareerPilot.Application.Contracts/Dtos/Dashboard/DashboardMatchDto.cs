using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Dashboard;

public record DashboardMatchDto(
    Guid JobMatchId,
    Guid JobId,
    string? JobTitle,
    JobMatchStatus Status,
    int? OverallScore,
    DateTime CreationTime
);
