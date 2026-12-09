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
using CareerPilot.Entities.Notifications;
using CareerPilot.Entities.Talent;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace CareerPilot.EntityFrameworkCore;

[ConnectionStringName(CareerPilotDbProperties.ConnectionStringName)]
public class CareerPilotDbContext : AbpDbContext<CareerPilotDbContext>, ICareerPilotDbContext
{
    public DbSet<IndividualProfile> IndividualProfiles { get; set; } = default!;
    public DbSet<CompanyMembership> CompanyMemberships { get; set; } = default!;
    public DbSet<CompanyInvitation> CompanyInvitations { get; set; } = default!;
    public DbSet<AiTask> AiTasks { get; set; } = default!;
    public DbSet<ResumeDocument> ResumeDocuments { get; set; } = default!;
    public DbSet<ResumeParse> ResumeParses { get; set; } = default!;
    public DbSet<Job> Jobs { get; set; } = default!;
    public DbSet<JobApplication> JobApplications { get; set; } = default!;
    public DbSet<UserConsent> UserConsents { get; set; } = default!;
    public DbSet<TextEmbedding> TextEmbeddings { get; set; } = default!;
    public DbSet<JobMatch> JobMatches { get; set; } = default!;
    public DbSet<CareerNote> CareerNotes { get; set; } = default!;
    public DbSet<Notification> Notifications { get; set; } = default!;
    public DbSet<InterviewPractice> InterviewPractices { get; set; } = default!;
    public DbSet<Candidate> Candidates { get; set; } = default!;
    public DbSet<CandidateResume> CandidateResumes { get; set; } = default!;
    public DbSet<CandidateNote> CandidateNotes { get; set; } = default!;
    public DbSet<PipelineEntry> PipelineEntries { get; set; } = default!;
    public DbSet<CandidateEvaluation> CandidateEvaluations { get; set; } = default!;
    public DbSet<CandidateFitScore> CandidateFitScores { get; set; } = default!;
    public DbSet<TalentAuditEntry> TalentAuditEntries { get; set; } = default!;

    public CareerPilotDbContext(DbContextOptions<CareerPilotDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureCareerPilot();
    }
}
