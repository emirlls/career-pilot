using CareerPilot;
using CareerPilot.Entities.Companies;
using CareerPilot.Entities.Profiles;
using CareerPilot.Repositories.Companies;
using CareerPilot.Repositories.Profiles;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace CareerPilot.EntityFrameworkCore;

[DependsOn(typeof(CareerPilotDomainModule), typeof(AbpEntityFrameworkCoreModule))]
public sealed class CareerPilotEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<CareerPilotDbContext>(options =>
        {
            options.AddDefaultRepositories<ICareerPilotDbContext>();
            options.AddRepository<IndividualProfile, EfCoreIndividualProfileRepository>();
            options.AddRepository<CompanyMembership, EfCoreCompanyMembershipRepository>();
            options.AddRepository<CompanyInvitation, EfCoreCompanyInvitationRepository>();
        });
    }
}
