using System.Collections.Generic;
using CareerPilot.Dtos.MyAccount;

namespace CareerPilot.Dtos.Dashboard;

/// <summary>The individual user's overview: what is set up, where applications stand and what needs attention.</summary>
public record IndividualDashboardDto(
    OnboardingDto Onboarding,
    DashboardResumeDto Resumes,
    DashboardApplicationsDto Applications,
    long PersonalJobCount,
    long CareerNoteCount,
    DashboardInterviewDto Interviews,
    IReadOnlyList<DashboardMatchDto> RecentMatches,
    int PendingAiTaskCount
);
