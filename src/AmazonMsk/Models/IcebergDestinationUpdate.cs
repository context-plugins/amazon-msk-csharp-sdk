using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record IcebergDestinationUpdate
{
    /// <summary>
    /// The maximum time, in seconds, that records buffer in MSK before being flushed to the destination. Allowed range: 300 to 900.
    /// </summary>
    [JsonPropertyName("DataFreshnessInSeconds")]
    public required int DataFreshnessInSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
