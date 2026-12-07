using CareerPilot.Entities.Companies;
using CareerPilot.Entities.AiTasks;
using CareerPilot.Entities.Profiles;
using CareerPilot.Entities.Documents;
using CareerPilot.Entities.Jobs;
using CareerPilot.Entities.Applications;
using CareerPilot.Extensions;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace CareerPilot.EntityFrameworkCore;

public class CareerPilotDbContext : AbpDbContext<CareerPilotDbContext>, ICareerPilotDbContext
{
    public DbSet<AiTask> AiTasks { get; set; } = default!;
    public DbSet<ResumeDocument> ResumeDocuments { get; set; } = default!;
    public DbSet<ResumeParse> ResumeParses { get; set; } = default!;
    public DbSet<IndividualProfile> IndividualProfiles { get; set; } = default!;
    public DbSet<CompanyMembership> CompanyMemberships { get; set; } = default!;
    public DbSet<CompanyInvitation> CompanyInvitations { get; set; } = default!;
    public DbSet<Job> Jobs { get; set; } = default!;
    public DbSet<JobApplication> JobApplications { get; set; } = default!;
    public DbSet<ApplicationStageHistory> ApplicationStageHistories { get; set; } = default!;

    public CareerPilotDbContext(DbContextOptions<CareerPilotDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ConfigureCareerPilot();
        builder.ApplySnakeCaseNamingToAllTables();
    }
}
