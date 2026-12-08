using CareerPilot.Constants;

namespace CareerPilot;

public static class CareerPilotDbProperties
{
    public static string DbTablePrefix { get; set; } = string.Empty;

    public static string? DbSchema { get; set; } = DatabaseConstants.SchemaName;

    public const string ConnectionStringName = DatabaseConstants.ConnectionStringName;
}
