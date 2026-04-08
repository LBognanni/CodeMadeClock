using System.Text.Json;
using System.Text.RegularExpressions;

namespace CodeMade.Graphics.Serialization;

/// <summary>
/// Shared JSON serializer defaults used across the application.
/// All deserialization should go through these options to ensure
/// consistent handling of trailing commas, comments, etc.
/// </summary>
public static partial class JsonDefaults
{
    /// <summary>
    /// Shared document options for JsonDocument.Parse calls.
    /// </summary>
    public static readonly JsonDocumentOptions DocumentOptions = new()
    {
        AllowTrailingCommas = true,
        CommentHandling = JsonCommentHandling.Skip
    };

    /// <summary>
    /// Creates a new JsonSerializerOptions with the shared reader defaults
    /// (trailing commas, comments). Callers can further customize the returned options.
    /// </summary>
    public static JsonSerializerOptions CreateOptions()
    {
        return new JsonSerializerOptions
        {
            AllowTrailingCommas = true,
            ReadCommentHandling = JsonCommentHandling.Skip
        };
    }

    /// <summary>
    /// Normalizes legacy "$type" discriminator values in JSON strings.
    /// Converts qualified names like "CodeMade.Clock.MinutesLayer, CodeMade.Clock"
    /// to simple names like "MinutesLayer".
    /// </summary>
    public static string NormalizeLegacyTypeDiscriminators(string json)
    {
        return LegacyTypePattern().Replace(json, "$1$2");
    }

    // Matches: "$type": "Some.Namespace.TypeName, AssemblyName"
    // Captures the last segment of the dotted name as the simple type name
    [GeneratedRegex("""("\$type"\s*:\s*")(?:[A-Za-z0-9_.]+\.)?([A-Za-z0-9_]+),\s*[A-Za-z0-9_.]+""")]
    private static partial Regex LegacyTypePattern();
}
