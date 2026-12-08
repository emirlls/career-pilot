using System;
using System.IO;
using CareerPilot.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace CareerPilot.EntityFrameworkCore;

/// <summary>Used by <c>dotnet ef</c> only. The connection string comes from configuration or <c>ConnectionStrings__Default</c>.</summary>
public class CareerPilotHttpApiHostDbContextFactory : IDesignTimeDbContextFactory<CareerPilotHttpApiHostDbContext>
{
    public CareerPilotHttpApiHostDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        var connectionString = configuration.GetConnectionString(CareerPilotDbProperties.ConnectionStringName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Set ConnectionStrings__Default before creating or applying migrations.");
        }

        var builder = new DbContextOptionsBuilder<CareerPilotHttpApiHostDbContext>()
            .UseNpgsql(connectionString, npgsql =>
            {
                npgsql.MigrationsHistoryTable(DatabaseConstants.MigrationHistoryTable);
                npgsql.UseVector();
            });

        return new CareerPilotHttpApiHostDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

        return new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();
    }
}
