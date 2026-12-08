using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Dashboard;

/// <param name="ByStage">Every stage with its count, zero included, in stage order.</param>
/// <param name="Active">Applications not yet rejected, withdrawn or saved only.</param>
public record DashboardApplicationsDto(
    int Total,
    int Active,
    IReadOnlyList<DashboardStageCountDto> ByStage,
    IReadOnlyList<DashboardFollowUpDto> UpcomingFollowUps,
    IReadOnlyList<DashboardStageChangeDto> RecentStageChanges
);

public record DashboardStageCountDto(ApplicationStage Stage, int Count);
