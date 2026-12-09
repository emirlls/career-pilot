using System;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.Assistant;
using CareerPilot.Constants;
using CareerPilot.Matching;
using CareerPilot.Workers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp;
using Volo.Abp.Application;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.DistributedLocking;
using Volo.Abp.Identity;
using Volo.Abp.Mapperly;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.TenantManagement;

namespace CareerPilot;

[DependsOn(
    typeof(CareerPilotDomainModule),
    typeof(CareerPilotApplicationContractsModule),
    typeof(AbpDddApplicationModule),
    typeof(AbpMapperlyModule),
    typeof(AbpBackgroundWorkersModule),
    typeof(AbpDistributedLockingAbstractionsModule),
    typeof(AbpIdentityDomainModule),
    typeof(AbpPermissionManagementDomainModule),
    typeof(AbpTenantManagementDomainModule)
)]
public class CareerPilotApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddMapperlyObjectMapper<CareerPilotApplicationModule>();

        var configuration = context.Services.GetConfiguration();
        var aiOptions = configuration.GetSection(LocalAiServiceOptions.SectionName).Get<LocalAiServiceOptions>()
                        ?? new LocalAiServiceOptions();
        var baseAddress = LocalAiServiceUrlValidator.Validate(aiOptions.BaseUrl);
        context.Services.Configure<LocalAiServiceOptions>(configuration.GetSection(LocalAiServiceOptions.SectionName));

        context.Services.AddHttpClient<IChatCompletionProvider, LocalAiChatCompletionProvider>(client =>
        {
            client.BaseAddress = baseAddress;
            client.Timeout = TimeSpan.FromSeconds(aiOptions.GetChatTimeoutSeconds());
        });
        context.Services.AddHttpClient<IResumeParsingProvider, LocalAiResumeParsingProvider>(client =>
        {
            client.BaseAddress = baseAddress;
            client.Timeout = TimeSpan.FromSeconds(aiOptions.GetResumeParseTimeoutSeconds());
        });
        context.Services.AddHttpClient<IJobRequirementExtractionProvider, LocalAiJobRequirementExtractionProvider>(client =>
        {
            client.BaseAddress = baseAddress;
            client.Timeout = TimeSpan.FromSeconds(aiOptions.GetChatTimeoutSeconds());
        });
        context.Services.AddHttpClient<IEmbeddingProvider, LocalAiEmbeddingProvider>(client =>
        {
            client.BaseAddress = baseAddress;
            client.Timeout = TimeSpan.FromSeconds(aiOptions.GetEmbeddingTimeoutSeconds());
        });

        context.Services.AddHttpClient<ICareerAssistantProvider, LocalAiCareerAssistantProvider>(client =>
        {
            client.BaseAddress = baseAddress;
            client.Timeout = TimeSpan.FromSeconds(aiOptions.GetChatTimeoutSeconds());
        });
        context.Services.AddHttpClient<IInterviewCoachProvider, LocalAiInterviewCoachProvider>(client =>
        {
            client.BaseAddress = baseAddress;
            client.Timeout = TimeSpan.FromSeconds(aiOptions.GetChatTimeoutSeconds());
        });

        context.Services.Configure<CareerAssistantOptions>(configuration.GetSection(CareerAssistantConstants.ConfigurationSection));
        context.Services.Configure<JobMatchScoringOptions>(configuration.GetSection(JobMatchConstants.ConfigurationSection));
    }

    public override async Task OnApplicationInitializationAsync(ApplicationInitializationContext context)
    {
        await context.AddBackgroundWorkerAsync<AiTaskProcessingWorker>();
        await context.AddBackgroundWorkerAsync<ResumeParseProcessingWorker>();
        await context.AddBackgroundWorkerAsync<JobMatchProcessingWorker>();
        await context.AddBackgroundWorkerAsync<CandidateProcessingWorker>();
        await context.AddBackgroundWorkerAsync<NotificationRetentionWorker>();
    }
}
