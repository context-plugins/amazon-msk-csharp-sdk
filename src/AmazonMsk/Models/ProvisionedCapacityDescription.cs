using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record ProvisionedCapacityDescription
{
    /// <summary>
    /// The number of microcontroller units (MCUs) allocated to each connector worker. The valid values are 1,2,4,8.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mcuCount")]
    public int? McuCount { get; init; }

    /// <summary>
    /// The number of workers that are allocated to the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workerCount")]
    public int? WorkerCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
