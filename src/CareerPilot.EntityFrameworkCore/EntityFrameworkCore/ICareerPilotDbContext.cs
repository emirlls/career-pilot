using CareerPilot.Entities.Companies;
using CareerPilot.Entities.AiTasks;
using CareerPilot.Entities.Profiles;
using CareerPilot.Entities.Documents;
using CareerPilot.Entities.Jobs;
using CareerPilot.Entities.Applications;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace CareerPilot.EntityFrameworkCore;

[ConnectionStringName(CareerPilotDbProperties.ConnectionStringName)]
public interface ICareerPilotDbContext : IEfCoreDbContext
{
    DbSet<AiTask> AiTasks { get; }
    DbSet<ResumeDocument> ResumeDocuments { get; }
    DbSet<ResumeParse> ResumeParses { get; }
    DbSet<IndividualProfile> IndividualProfiles { get; }
    DbSet<CompanyMembership> CompanyMemberships { get; }
    DbSet<CompanyInvitation> CompanyInvitations { get; }
    DbSet<Job> Jobs { get; }
    DbSet<JobApplication> JobApplications { get; }
    DbSet<ApplicationStageHistory> ApplicationStageHistories { get; }
}
