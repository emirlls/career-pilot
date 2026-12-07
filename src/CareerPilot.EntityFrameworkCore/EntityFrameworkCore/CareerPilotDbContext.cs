using CareerPilot.Entities.Companies;
using CareerPilot.Entities.Profiles;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace CareerPilot.EntityFrameworkCore;

public class CareerPilotDbContext : AbpDbContext<CareerPilotDbContext>, ICareerPilotDbContext
{
    public DbSet<IndividualProfile> IndividualProfiles { get; set; } = default!;
    public DbSet<CompanyMembership> CompanyMemberships { get; set; } = default!;
    public DbSet<CompanyInvitation> CompanyInvitations { get; set; } = default!;

    public CareerPilotDbContext(DbContextOptions<CareerPilotDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ConfigureCareerPilot();
    }
}
