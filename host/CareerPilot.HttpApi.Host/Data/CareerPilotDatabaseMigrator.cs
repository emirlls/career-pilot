using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Data;

public sealed class CareerPilotDatabaseMigrator : ITransientDependency
{
    private readonly IServiceScopeFactory _scopeFactory;

    public CareerPilotDatabaseMigrator(IServiceScopeFactory scopeFactory) => _scopeFactory = scopeFactory;

    public async Task MigrateAndSeedAsync(CancellationToken cancellationToken = default)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<CareerPilotHostDbContext>();
        await dbContext.Database.MigrateAsync(cancellationToken);
        await scope.ServiceProvider.GetRequiredService<IDataSeeder>().SeedAsync(new DataSeedContext());
    }
}
