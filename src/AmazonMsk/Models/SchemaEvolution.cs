using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record SchemaEvolution
{
    /// <summary>
    /// Whether to allow MSK to evolve the destination table's schema. Must be false for the current release.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableSchemaEvolution")]
    public bool? EnableSchemaEvolution { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
