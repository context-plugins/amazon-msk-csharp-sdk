using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record AutoScalingDescription
{
    /// <summary>
    /// The maximum number of workers allocated to the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxWorkerCount")]
    public int? MaxWorkerCount { get; init; }

    /// <summary>
    /// The number of microcontroller units (MCUs) allocated to each connector worker. The valid values are 1,2,4,8.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mcuCount")]
    public int? McuCount { get; init; }

    /// <summary>
    /// The minimum number of workers allocated to the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minWorkerCount")]
    public int? MinWorkerCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scaleInPolicy")]
    public ScaleInPolicyDescription? ScaleInPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scaleOutPolicy")]
    public ScaleOutPolicyDescription? ScaleOutPolicy { get; init; }

    /// <summary>
    /// The maximum number of tasks allocated to the connector during autoscaling operations. Must be at least equal to maxWorkerCount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxAutoscalingTaskCount")]
    public int? MaxAutoscalingTaskCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
