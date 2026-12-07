using CareerPilot;
using Volo.Abp.Application;
using Volo.Abp.Mapperly;
using Volo.Abp.Modularity;

namespace CareerPilot;

[DependsOn(
    typeof(CareerPilotDomainModule),
    typeof(CareerPilotApplicationContractsModule),
    typeof(AbpDddApplicationModule),
    typeof(AbpMapperlyModule))]
public sealed class CareerPilotApplicationModule : AbpModule { }
