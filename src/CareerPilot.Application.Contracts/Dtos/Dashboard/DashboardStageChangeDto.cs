using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Dashboard;

public record DashboardStageChangeDto(
    Guid JobApplicationId,
    string Position,
    string CompanyName,
    ApplicationStage Stage,
    DateTime ChangedAt
);
