using CareerPilot.Entities.Companies;
using CareerPilot.Entities.Profiles;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace CareerPilot.EntityFrameworkCore;

[ConnectionStringName(CareerPilotDbProperties.ConnectionStringName)]
public interface ICareerPilotDbContext : IEfCoreDbContext
{
    DbSet<IndividualProfile> IndividualProfiles { get; }
    DbSet<CompanyMembership> CompanyMemberships { get; }
    DbSet<CompanyInvitation> CompanyInvitations { get; }
}
