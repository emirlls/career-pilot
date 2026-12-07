using CareerPilot;
using CareerPilot.EntityFrameworkCore;
using CareerPilot.HttpApi;
using CareerPilot.Constants;
using CareerPilot.AI;
using CareerPilot.BackgroundWorkers;
using CareerPilot.Entities.Documents;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Account;
using Volo.Abp.Autofac;
using Volo.Abp.BlobStoring;
using Volo.Abp.BlobStoring.FileSystem;
using Volo.Abp.AspNetCore.Serilog;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.PostgreSql;
using Volo.Abp.Identity;
using Volo.Abp.Identity.AspNetCore;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.Modularity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.OpenIddict;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.HttpApi;
using Volo.Abp.PermissionManagement.Identity;
using Volo.Abp.PermissionManagement.OpenIddict;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.Swashbuckle;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;
using Volo.Abp;

namespace CareerPilot;

[DependsOn(
    typeof(CareerPilotApplicationModule),
    typeof(CareerPilotEntityFrameworkCoreModule),
    typeof(CareerPilotHttpApiModule),
    typeof(AbpAutofacModule),
    typeof(AbpBlobStoringFileSystemModule),
    typeof(AbpAspNetCoreSerilogModule),
    typeof(AbpSwashbuckleModule),
    typeof(AbpEntityFrameworkCorePostgreSqlModule),
    typeof(AbpAccountApplicationModule),
    typeof(AbpAccountHttpApiModule),
    typeof(AbpIdentityApplicationModule),
    typeof(AbpIdentityAspNetCoreModule),
    typeof(AbpIdentityEntityFrameworkCoreModule),
    typeof(AbpIdentityHttpApiModule),
    typeof(AbpOpenIddictAspNetCoreModule),
    typeof(AbpOpenIddictEntityFrameworkCoreModule),
    typeof(AbpPermissionManagementApplicationModule),
    typeof(AbpPermissionManagementHttpApiModule),
    typeof(AbpPermissionManagementDomainIdentityModule),
    typeof(AbpPermissionManagementDomainOpenIddictModule),
    typeof(AbpPermissionManagementEntityFrameworkCoreModule),
    typeof(AbpSettingManagementEntityFrameworkCoreModule),
    typeof(AbpTenantManagementApplicationModule),
    typeof(AbpTenantManagementHttpApiModule),
    typeof(AbpTenantManagementEntityFrameworkCoreModule))]
public sealed class CareerPilotHttpApiHostModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();
        Configure<AbpMultiTenancyOptions>(options => options.IsEnabled = true);
        Configure<AbpBlobStoringOptions>(options =>
        {
            options.Containers.Configure<ResumeDocumentBlobContainer>(container =>
                container.UseFileSystem(fileSystem =>
                    fileSystem.BasePath = configuration["BlobStoring:FileSystemPath"]
                        ?? Path.Combine(AppContext.BaseDirectory, "data", "documents")));
        });
        Configure<AbpDbContextOptions>(options => options.UseNpgsql(
            npgsqlOptions => npgsqlOptions.MigrationsHistoryTable(DatabaseConstants.MigrationsHistory)));

        var localAiBaseUrl = LocalAiServiceUrlValidator.Validate(
            configuration["Ai:BaseUrl"] ?? "http://127.0.0.1:8000");
        context.Services.AddHttpClient<ILocalAiChatClient, LocalAiChatClient>(httpClient =>
        {
            httpClient.BaseAddress = localAiBaseUrl;
            httpClient.Timeout = TimeSpan.FromSeconds(125);
        });
        context.Services.AddHttpClient<ILocalAiResumeClient, LocalAiResumeClient>(httpClient =>
        {
            httpClient.BaseAddress = localAiBaseUrl;
            httpClient.Timeout = TimeSpan.FromSeconds(180);
        });
        context.Services.AddHostedService<AiTaskPollingWorker>();
        context.Services.AddHostedService<ResumeParsePollingWorker>();

        context.Services.AddAbpDbContext<CareerPilotHostDbContext>(options =>
        {
            options.AddDefaultRepositories(includeAllEntities: true);
            options.ReplaceDbContext<ICareerPilotDbContext>();
        });

        context.Services.AddHealthChecks().AddCheck("application", () =>
            Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy());
        context.Services.AddAbpSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
            {
                Title = "CareerPilot API",
                Version = "v1"
            });
        });
    }

    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {
        var app = context.GetApplicationBuilder();
        app.UseAbpRequestLocalization();
        app.UseCorrelationId();
        app.UseRouting();
        app.UseAuthentication();
        app.UseMultiTenancy();
        app.UseUnitOfWork();
        app.UseAuthorization();
        app.UseSwagger();
        app.UseAbpSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "CareerPilot API"));
        app.UseConfiguredEndpoints(endpoints => endpoints.MapHealthChecks("/health"));
    }
}
