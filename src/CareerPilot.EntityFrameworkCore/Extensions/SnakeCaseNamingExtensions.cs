using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace CareerPilot.Extensions;

public static class SnakeCaseNamingExtensions
{
    public static void ApplySnakeCaseNamingToAllTables(this ModelBuilder modelBuilder)
    {
        var candidates = modelBuilder.Model.GetEntityTypes()
            .Where(entityType => entityType.GetTableName() is not null)
            .ToArray();

        foreach (var jsonRoot in candidates.Where(entityType =>
                     entityType.IsMappedToJson() &&
                     entityType.FindOwnership()?.PrincipalEntityType.IsMappedToJson() == false))
        {
            if (jsonRoot.GetContainerColumnName() is { } containerColumnName)
            {
                jsonRoot.SetContainerColumnName(ToSnakeCase(containerColumnName));
            }
        }

        var mappedEntities = candidates.Where(entityType => !entityType.IsMappedToJson()).ToArray();

        foreach (var entityType in mappedEntities)
        {
            entityType.SetTableName(ToSnakeCase(entityType.GetTableName()!));

            foreach (var property in entityType.GetProperties())
            {
                var columnName = property.GetColumnName();
                if (columnName is not null)
                {
                    property.SetColumnName(ToSnakeCase(columnName));
                }
            }
        }

        foreach (var entityType in mappedEntities)
        {
            foreach (var key in entityType.GetKeys())
            {
                if (key.GetName() is { } name)
                {
                    key.SetName(ToSnakeCase(name));
                }
            }

            foreach (var foreignKey in entityType.GetForeignKeys())
            {
                if (foreignKey.GetConstraintName() is { } name)
                {
                    foreignKey.SetConstraintName(ToSnakeCase(name));
                }
            }

            foreach (var index in entityType.GetIndexes())
            {
                if (index.GetDatabaseName() is { } name)
                {
                    index.SetDatabaseName(ToSnakeCase(name));
                }
            }
        }
    }

    private static string ToSnakeCase(string value)
    {
        var result = new System.Text.StringBuilder(value.Length + 8);
        for (var index = 0; index < value.Length; index++)
        {
            var character = value[index];
            var hasPrevious = index > 0;
            var hasNext = index + 1 < value.Length;
            var previous = hasPrevious ? value[index - 1] : '\0';
            var next = hasNext ? value[index + 1] : '\0';
            var startsNewWord = char.IsUpper(character) && hasPrevious &&
                (char.IsLower(previous) || char.IsDigit(previous) ||
                 (char.IsUpper(previous) && hasNext && char.IsLower(next)));

            if (startsNewWord && previous != '_')
            {
                result.Append('_');
            }

            result.Append(char.ToLowerInvariant(character));
        }

        return result.ToString();
    }
}
