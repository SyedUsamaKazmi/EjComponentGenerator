using System.Text.Json;
using System.Text.Json.Serialization;

namespace EjComponentGenerator.Core.Spec;

/// <summary>
/// Converts a spec to and from JSON. Pure: no file access (see <see cref="FileSpecRepository"/>).
/// Enums are stored as strings so the JSON stays readable and survives reordering of enum members.
/// </summary>
public static class SpecSerializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() },
    };

    public static string ToJson(ComponentSpec spec) => JsonSerializer.Serialize(spec, Options);

    public static ComponentSpec FromJson(string json) =>
        JsonSerializer.Deserialize<ComponentSpec>(json, Options)
        ?? throw new InvalidDataException("Spec file is empty or not valid JSON.");
}
