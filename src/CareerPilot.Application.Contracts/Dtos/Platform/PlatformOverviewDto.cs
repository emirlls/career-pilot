namespace CareerPilot.Dtos.Platform;

/// <summary>Platform-wide totals; the "New" counts cover the last <c>PlatformConstants.RecentDays</c> days.</summary>
public record PlatformOverviewDto(
    long Users,
    long ActiveUsers,
    long NewUsers,
    long Companies,
    long NewCompanies,
    long CompanyJobs,
    long PublishedJobs,
    long PersonalJobs,
    long Candidates,
    long ResumeDocuments,
    long JobApplications
);
