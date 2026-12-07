using CareerPilot;
using Volo.Abp.BlobStoring;
using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace CareerPilot;

[DependsOn(typeof(AbpDddDomainModule), typeof(AbpBlobStoringModule), typeof(CareerPilotDomainSharedModule))]
public sealed class CareerPilotDomainModule : AbpModule { }
