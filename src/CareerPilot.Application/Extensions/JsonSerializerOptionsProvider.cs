using System.Text.Json;
using System.Text.Json.Serialization;

namespace CareerPilot.Extensions;

/// <summary>Shared serializer settings for the JSON stored in the database and exchanged with the AI service.</summary>
public static class JsonSerializerOptionsProvider
{
    public static JsonSerializerOptions Web { get; } = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };
}
