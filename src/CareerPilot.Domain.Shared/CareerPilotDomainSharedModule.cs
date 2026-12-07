using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Volo.Abp.Validation;
using Volo.Abp.Domain;
using Volo.Abp.VirtualFileSystem;

namespace CareerPilot;

[DependsOn(typeof(AbpDddDomainSharedModule), typeof(AbpValidationModule))]
public sealed class CareerPilotDomainSharedModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpVirtualFileSystemOptions>(options =>
            options.FileSets.AddEmbedded<CareerPilotDomainSharedModule>());

        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Add<CareerPilotResource>("tr")
                .AddVirtualJson("/Localization/CareerPilot");
            options.DefaultResourceType = typeof(CareerPilotResource);
            options.Languages.Add(new LanguageInfo("tr", "tr", "Türkçe"));
            options.Languages.Add(new LanguageInfo("en", "en", "English"));
        });
    }
}
