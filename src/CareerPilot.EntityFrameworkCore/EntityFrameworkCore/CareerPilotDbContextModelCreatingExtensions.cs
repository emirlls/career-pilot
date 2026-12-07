using CareerPilot.Extensions;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;

namespace CareerPilot.EntityFrameworkCore;

public static class CareerPilotDbContextModelCreatingExtensions
{
    /// <summary>
    /// Maps the module's entities. Call it from any DbContext that hosts the module (the module's own
    /// context, a host's migrations context ...) to get an identical model everywhere.
    /// </summary>
    public static void ConfigureCareerPilot(this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        builder.ApplyConfigurationsFromAssembly(typeof(CareerPilotDbContext).Assembly);
        builder.ApplySnakeCaseNaming(CareerPilotDbProperties.DbSchema);
    }
}
