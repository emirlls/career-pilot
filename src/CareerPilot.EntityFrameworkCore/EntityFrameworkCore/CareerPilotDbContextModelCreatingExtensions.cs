using Microsoft.EntityFrameworkCore;

namespace CareerPilot.EntityFrameworkCore;

public static class CareerPilotDbContextModelCreatingExtensions
{
    public static void ConfigureCareerPilot(this ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(CareerPilotDbContext).Assembly);
        foreach (var entity in builder.Model.GetEntityTypes().Where(entity => entity.GetSchema() == CareerPilotDbProperties.DbSchema))
        {
            entity.SetTableName(ToSnakeCase(entity.GetTableName()!));
            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(ToSnakeCase(property.GetColumnName()));
            }
        }
    }

    private static string ToSnakeCase(string value)
    {
        var result = new System.Text.StringBuilder(value.Length + 8);
        for (var index = 0; index < value.Length; index++)
        {
            var character = value[index];
            if (char.IsUpper(character) && index > 0 && value[index - 1] != '_')
            {
                result.Append('_');
            }
            result.Append(char.ToLowerInvariant(character));
        }
        return result.ToString();
    }
}
