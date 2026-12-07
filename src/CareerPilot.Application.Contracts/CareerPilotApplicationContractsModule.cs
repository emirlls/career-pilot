using Volo.Abp.Application;
using Volo.Abp.Authorization;
using Volo.Abp.Modularity;

namespace CareerPilot;

[DependsOn(typeof(CareerPilotDomainSharedModule), typeof(AbpDddApplicationContractsModule), typeof(AbpAuthorizationModule))]
public sealed class CareerPilotApplicationContractsModule : AbpModule { }
