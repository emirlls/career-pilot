using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Dashboard;

/// <param name="IsOverdue">The follow-up date has passed.</param>
public record DashboardFollowUpDto(
    Guid JobApplicationId,
    string Position,
    string CompanyName,
    ApplicationStage Stage,
    DateTime FollowUpAt,
    bool IsOverdue
);
