using CareerPilot.Entities.AiTasks;
using CareerPilot.Entities.CareerNotes;
using CareerPilot.Entities.Companies;
using CareerPilot.Entities.Consents;
using CareerPilot.Entities.Documents;
using CareerPilot.Entities.IndividualProfiles;
using CareerPilot.Entities.Interviews;
using CareerPilot.Entities.JobApplications;
using CareerPilot.Entities.Jobs;
using CareerPilot.Entities.Matching;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace CareerPilot.EntityFrameworkCore;

/// <summary>
/// Repositories depend on this interface rather than the concrete context, so a host application can
/// merge the module into its own DbContext with <c>[ReplaceDbContext(typeof(ICareerPilotDbContext))]</c>.
/// </summary>
[ConnectionStringName(CareerPilotDbProperties.ConnectionStringName)]
public interface ICareerPilotDbContext : IEfCoreDbContext
{
    DbSet<IndividualProfile> IndividualProfiles { get; }
    DbSet<CompanyMembership> CompanyMemberships { get; }
    DbSet<CompanyInvitation> CompanyInvitations { get; }
    DbSet<AiTask> AiTasks { get; }
    DbSet<ResumeDocument> ResumeDocuments { get; }
    DbSet<ResumeParse> ResumeParses { get; }
    DbSet<Job> Jobs { get; }
    DbSet<JobApplication> JobApplications { get; }
    DbSet<UserConsent> UserConsents { get; }
    DbSet<TextEmbedding> TextEmbeddings { get; }
    DbSet<JobMatch> JobMatches { get; }
    DbSet<CareerNote> CareerNotes { get; }
    DbSet<InterviewPractice> InterviewPractices { get; }
}
