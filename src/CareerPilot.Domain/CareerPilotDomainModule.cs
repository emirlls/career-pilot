using CareerPilot;
using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace CareerPilot;

[DependsOn(typeof(AbpDddDomainModule), typeof(CareerPilotDomainSharedModule))]
public sealed class CareerPilotDomainModule : AbpModule { }
