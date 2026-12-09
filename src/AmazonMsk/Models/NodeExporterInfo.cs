using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record NodeExporterInfo
{
    /// <summary>
    /// Indicates whether you want to turn on or turn off the Node Exporter.
    /// </summary>
    [JsonPropertyName("EnabledInBroker")]
    public required bool EnabledInBroker { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
