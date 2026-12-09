using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record JmxExporterInfo
{
    /// <summary>
    /// Indicates whether you want to turn on or turn off the JMX Exporter.
    /// </summary>
    [JsonPropertyName("EnabledInBroker")]
    public required bool EnabledInBroker { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
