using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record ProvisionedCapacityUpdate
{
    /// <summary>
    /// The number of microcontroller units (MCUs) allocated to each connector worker. The valid values are 1,2,4,8.
    /// </summary>
    [JsonPropertyName("mcuCount")]
    public required int McuCount { get; init; }

    /// <summary>
    /// The number of workers that are allocated to the connector.
    /// </summary>
    [JsonPropertyName("workerCount")]
    public required int WorkerCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
