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
using CareerPilot.Extensions;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.OpenIddict.Applications;
using Volo.Abp.OpenIddict.Authorizations;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.OpenIddict.Scopes;
using Volo.Abp.OpenIddict.Tokens;
using Volo.Abp.PermissionManagement;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;

namespace CareerPilot.EntityFrameworkCore;

/// <summary>
/// The host's single DbContext: it replaces the module contexts at runtime (one connection and one
/// transaction per unit of work) and is the context migrations are generated from.
/// Every table is snake_case and ABP module tables carry no "Abp" prefix (see <see cref="AbpModuleTableNames"/>).
/// </summary>
[ReplaceDbContext(typeof(ICareerPilotDbContext))]
[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(IOpenIddictDbContext))]
[ReplaceDbContext(typeof(IPermissionManagementDbContext))]
[ReplaceDbContext(typeof(ISettingManagementDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName(CareerPilotDbProperties.ConnectionStringName)]
public class CareerPilotHttpApiHostDbContext :
    AbpDbContext<CareerPilotHttpApiHostDbContext>,
    ICareerPilotDbContext,
    IIdentityDbContext,
    IOpenIddictDbContext,
    IPermissionManagementDbContext,
    ISettingManagementDbContext,
    ITenantManagementDbContext
{
    // CareerPilot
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

    // Identity
    public DbSet<IdentityUser> Users { get; set; } = default!;
    public DbSet<IdentityRole> Roles { get; set; } = default!;
    public DbSet<IdentityClaimType> ClaimTypes { get; set; } = default!;
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; } = default!;
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; } = default!;
    public DbSet<IdentityLinkUser> LinkUsers { get; set; } = default!;
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; } = default!;
    public DbSet<IdentitySession> Sessions { get; set; } = default!;

    // OpenIddict
    public DbSet<OpenIddictApplication> Applications { get; set; } = default!;
    public DbSet<OpenIddictAuthorization> Authorizations { get; set; } = default!;
    public DbSet<OpenIddictScope> Scopes { get; set; } = default!;
    public DbSet<OpenIddictToken> Tokens { get; set; } = default!;

    // Permission management
    public DbSet<PermissionGroupDefinitionRecord> PermissionGroups { get; set; } = default!;
    public DbSet<PermissionDefinitionRecord> Permissions { get; set; } = default!;
    public DbSet<PermissionGrant> PermissionGrants { get; set; } = default!;
    public DbSet<ResourcePermissionGrant> ResourcePermissionGrants { get; set; } = default!;

    // Setting management
    public DbSet<Setting> Settings { get; set; } = default!;
    public DbSet<SettingDefinitionRecord> SettingDefinitionRecords { get; set; } = default!;

    // Tenant management
    public DbSet<Tenant> Tenants { get; set; } = default!;
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; } = default!;

    static CareerPilotHttpApiHostDbContext()
    {
        AbpModuleTableNames.Configure();
    }

    public CareerPilotHttpApiHostDbContext(DbContextOptions<CareerPilotHttpApiHostDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureTenantManagement();
        builder.ConfigureCareerPilot();
        builder.ConfigureCareerPilotVectorStore();

        // ABP module tables follow the same PostgreSQL convention as the module: users, permission_grants ...
        builder.ApplySnakeCaseNamingToAllTables();
    }
}
