using Microsoft.EntityFrameworkCore;
using CareerPilot.EntityFrameworkCore;
using CareerPilot.Extensions;
using CareerPilot.Entities.Companies;
using CareerPilot.Entities.AiTasks;
using CareerPilot.Entities.Profiles;
using CareerPilot.Entities.Documents;
using CareerPilot.Entities.Jobs;
using CareerPilot.Entities.Applications;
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

namespace CareerPilot;

[ReplaceDbContext(typeof(ICareerPilotDbContext))]
[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(IOpenIddictDbContext))]
[ReplaceDbContext(typeof(IPermissionManagementDbContext))]
[ReplaceDbContext(typeof(ISettingManagementDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public sealed class CareerPilotHostDbContext : AbpDbContext<CareerPilotHostDbContext>,
    ICareerPilotDbContext,
    IIdentityDbContext,
    IOpenIddictDbContext,
    IPermissionManagementDbContext,
    ISettingManagementDbContext,
    ITenantManagementDbContext
{
    public DbSet<IndividualProfile> IndividualProfiles { get; set; } = default!;
    public DbSet<CompanyMembership> CompanyMemberships { get; set; } = default!;
    public DbSet<CompanyInvitation> CompanyInvitations { get; set; } = default!;
    public DbSet<AiTask> AiTasks { get; set; } = default!;
    public DbSet<ResumeDocument> ResumeDocuments { get; set; } = default!;
    public DbSet<ResumeParse> ResumeParses { get; set; } = default!;
    public DbSet<Job> Jobs { get; set; } = default!;
    public DbSet<JobApplication> JobApplications { get; set; } = default!;
    public DbSet<ApplicationStageHistory> ApplicationStageHistories { get; set; } = default!;
    public DbSet<IdentityUser> Users { get; set; } = default!;
    public DbSet<IdentityRole> Roles { get; set; } = default!;
    public DbSet<IdentityClaimType> ClaimTypes { get; set; } = default!;
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; } = default!;
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; } = default!;
    public DbSet<IdentityLinkUser> LinkUsers { get; set; } = default!;
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; } = default!;
    public DbSet<IdentitySession> Sessions { get; set; } = default!;
    public DbSet<OpenIddictApplication> Applications { get; set; } = default!;
    public DbSet<OpenIddictAuthorization> Authorizations { get; set; } = default!;
    public DbSet<OpenIddictScope> Scopes { get; set; } = default!;
    public DbSet<OpenIddictToken> Tokens { get; set; } = default!;
    public DbSet<PermissionGroupDefinitionRecord> PermissionGroups { get; set; } = default!;
    public DbSet<PermissionDefinitionRecord> Permissions { get; set; } = default!;
    public DbSet<PermissionGrant> PermissionGrants { get; set; } = default!;
    public DbSet<ResourcePermissionGrant> ResourcePermissionGrants { get; set; } = default!;
    public DbSet<Setting> Settings { get; set; } = default!;
    public DbSet<SettingDefinitionRecord> SettingDefinitionRecords { get; set; } = default!;
    public DbSet<Tenant> Tenants { get; set; } = default!;
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; } = default!;

    public CareerPilotHostDbContext(DbContextOptions<CareerPilotHostDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureTenantManagement();
        builder.ConfigureCareerPilot();
        builder.ApplySnakeCaseNamingToAllTables();
    }
}
