using CareerPilot.ExceptionHandling;
using CareerPilot.Localization;
using Localization.Resources.AbpUi;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.AspNetCore.ExceptionHandling;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;

namespace CareerPilot;

[DependsOn(
    typeof(CareerPilotApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule)
)]
public class CareerPilotHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(CareerPilotHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<CareerPilotResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });

        Configure<AbpExceptionHttpStatusCodeOptions>(options =>
        {
            foreach (var (code, statusCode) in CareerPilotHttpStatusCodes.GetAll())
            {
                options.Map(code, statusCode);
            }
        });
    }
}
