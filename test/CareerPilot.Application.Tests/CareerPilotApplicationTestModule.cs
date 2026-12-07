using CareerPilot.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp;
using Volo.Abp.Autofac;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Sqlite;
using Volo.Abp.Modularity;
using Volo.Abp.Testing;
using Volo.Abp.Uow;

namespace CareerPilot;

[DependsOn(
    typeof(CareerPilotApplicationModule),
    typeof(CareerPilotEntityFrameworkCoreModule),
    typeof(AbpEntityFrameworkCoreSqliteModule),
    typeof(AbpUnitOfWorkModule),
    typeof(AbpAutofacModule),
    typeof(AbpTestBaseModule))]
public sealed class CareerPilotApplicationTestModule : AbpModule
{
    private static readonly SqliteConnection DatabaseConnection = CreateDatabaseConnection();

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpDbContextOptions>(options =>
            options.Configure(configurationContext =>
                configurationContext.DbContextOptions.UseSqlite(DatabaseConnection)));
    }

    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {
        using var serviceScope = context.ServiceProvider.CreateScope();
        var dbContext = serviceScope.ServiceProvider.GetRequiredService<CareerPilotDbContext>();
        dbContext.Database.EnsureCreated();
    }

    private static SqliteConnection CreateDatabaseConnection()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        return connection;
    }
}
