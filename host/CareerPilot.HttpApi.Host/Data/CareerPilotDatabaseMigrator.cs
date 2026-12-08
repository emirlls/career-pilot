using System;
using System.Threading.Tasks;
using CareerPilot.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;
using Volo.Abp.Uow;

namespace CareerPilot.Data;

public class CareerPilotDatabaseMigrator : ITransientDependency
{
    private readonly IServiceScopeFactory _iServiceScopeFactory;
    private readonly IConfiguration _iConfiguration;
    private readonly ILogger<CareerPilotDatabaseMigrator> _iLogger;

    public CareerPilotDatabaseMigrator(
        IServiceScopeFactory serviceScopeFactory,
        IConfiguration configuration,
        ILogger<CareerPilotDatabaseMigrator> logger
    )
    {
        _iServiceScopeFactory = serviceScopeFactory;
        _iConfiguration = configuration;
        _iLogger = logger;
    }

    public async Task MigrateSchemaAsync()
    {
        using var scope = _iServiceScopeFactory.CreateScope();

        _iLogger.LogInformation("Applying database migrations...");
        await scope.ServiceProvider.GetRequiredService<CareerPilotHttpApiHostDbContext>().Database.MigrateAsync();
    }

    public async Task SeedAsync()
    {
        using var scope = _iServiceScopeFactory.CreateScope();

        _iLogger.LogInformation("Seeding initial data...");
        await scope.ServiceProvider.GetRequiredService<IDataSeeder>().SeedAsync(
            new DataSeedContext()
                .WithProperty(IdentityDataSeedContributor.AdminEmailPropertyName,
                    _iConfiguration["Seed:AdminEmail"] ?? IdentityDataSeedContributor.AdminEmailDefaultValue)
                .WithProperty(IdentityDataSeedContributor.AdminPasswordPropertyName,
                    _iConfiguration["Seed:AdminPassword"] ?? IdentityDataSeedContributor.AdminPasswordDefaultValue)
        );
        await ConfirmAdminEmailAsync(scope.ServiceProvider);

        _iLogger.LogInformation("Database is ready.");
    }

    /// <summary>
    /// The seeded admin has no inbox to confirm an address from; inviting company owners requires a verified
    /// e-mail, so a fresh database would otherwise start with an administrator that cannot complete that flow.
    /// </summary>
    private static async Task ConfirmAdminEmailAsync(IServiceProvider services)
    {
        using var unitOfWork = services.GetRequiredService<IUnitOfWorkManager>().Begin(requiresNew: true);
        var identityUserManager = services.GetRequiredService<IdentityUserManager>();

        var admin = await identityUserManager.FindByNameAsync(IdentityDataSeedContributor.AdminUserNameDefaultValue);
        if (admin is { EmailConfirmed: false })
        {
            admin.SetEmailConfirmed(true);
            (await identityUserManager.UpdateAsync(admin)).CheckErrors();
        }

        await unitOfWork.CompleteAsync();
    }
}
