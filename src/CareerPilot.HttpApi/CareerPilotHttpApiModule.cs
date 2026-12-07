using CareerPilot;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Modularity;

namespace CareerPilot.HttpApi;

[DependsOn(typeof(CareerPilotApplicationContractsModule), typeof(AbpAspNetCoreMvcModule))]
public sealed class CareerPilotHttpApiModule : AbpModule { }
