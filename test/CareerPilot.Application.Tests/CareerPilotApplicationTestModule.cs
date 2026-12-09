using System;
using CareerPilot.AiServices;
using CareerPilot.Blobs;
using CareerPilot.Companies;
using CareerPilot.EntityFrameworkCore;
using CareerPilot.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.BlobStoring;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Sqlite;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.Timing;
using Volo.Abp.Uow;

namespace CareerPilot;

/// <summary>
/// The real application and EF Core layers on an in-memory SQLite database. The local AI service is replaced by
/// scriptable fakes, so the queue, retry and approval flows run without a model.
/// </summary>
[DependsOn(
    typeof(CareerPilotApplicationModule),
    typeof(CareerPilotEntityFrameworkCoreModule),
    typeof(CareerPilotTestBaseModule),
    typeof(AbpEntityFrameworkCoreSqliteModule)
)]
public class CareerPilotApplicationTestModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpClockOptions>(options => options.Kind = DateTimeKind.Utc);
        Configure<AbpBackgroundWorkerOptions>(options => options.IsEnabled = false);
        Configure<AbpBlobStoringOptions>(options =>
        {
            options.Containers.ConfigureDefault(container => container.ProviderType = typeof(InMemoryBlobProvider));
        });

        // Permission and tenant tables live in the host database, which these tests do not create.
        Configure<PermissionManagementOptions>(options =>
        {
            options.SaveStaticPermissionsToDatabase = false;
            options.IsDynamicPermissionStoreEnabled = false;
        });

        context.Services.Replace(ServiceDescriptor.Singleton<IDynamicPermissionDefinitionStore, NullDynamicPermissionDefinitionStore>());
        context.Services.AddAlwaysDisableUnitOfWorkTransaction();

        context.Services.Replace(ServiceDescriptor.Singleton<IChatCompletionProvider>(provider =>
            provider.GetRequiredService<FakeChatCompletionProvider>()));
        context.Services.Replace(ServiceDescriptor.Singleton<IResumeParsingProvider>(provider =>
            provider.GetRequiredService<FakeResumeParsingProvider>()));
        context.Services.Replace(ServiceDescriptor.Singleton<IJobRequirementExtractionProvider>(provider =>
            provider.GetRequiredService<FakeJobRequirementExtractionProvider>()));
        context.Services.Replace(ServiceDescriptor.Singleton<IEmbeddingProvider>(provider =>
            provider.GetRequiredService<FakeEmbeddingProvider>()));
        context.Services.Replace(ServiceDescriptor.Singleton<ICareerAssistantProvider>(provider =>
            provider.GetRequiredService<FakeCareerAssistantProvider>()));
        context.Services.Replace(ServiceDescriptor.Singleton<IInterviewCoachProvider>(provider =>
            provider.GetRequiredService<FakeInterviewCoachProvider>()));
        context.Services.Replace(ServiceDescriptor.Transient<IUserAccountService>(provider =>
            provider.GetRequiredService<FakeUserAccountService>()));
        context.Services.Replace(ServiceDescriptor.Transient<ICompanyInvitationMailer>(provider =>
            provider.GetRequiredService<FakeCompanyInvitationMailer>()));

        var connection = CreateDatabaseAndGetConnection();
        Configure<AbpDbContextOptions>(options =>
        {
            options.Configure(configurationContext => configurationContext.DbContextOptions.UseSqlite(connection));
        });
    }

    private static SqliteConnection CreateDatabaseAndGetConnection()
    {
        var connection = new AbpUnitTestSqliteConnection("Data Source=:memory:");
        connection.Open();

        new CareerPilotDbContext(new DbContextOptionsBuilder<CareerPilotDbContext>().UseSqlite(connection).Options)
            .GetService<IRelationalDatabaseCreator>()
            .CreateTables();

        return connection;
    }
}
