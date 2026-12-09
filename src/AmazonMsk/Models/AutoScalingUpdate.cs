using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record AutoScalingUpdate
{
    /// <summary>
    /// The target maximum number of workers allocated to the connector.
    /// </summary>
    [JsonPropertyName("maxWorkerCount")]
    public required int MaxWorkerCount { get; init; }

    /// <summary>
    /// The target number of microcontroller units (MCUs) allocated to each connector worker. The valid values are 1,2,4,8.
    /// </summary>
    [JsonPropertyName("mcuCount")]
    public required int McuCount { get; init; }

    /// <summary>
    /// The target minimum number of workers allocated to the connector.
    /// </summary>
    [JsonPropertyName("minWorkerCount")]
    public required int MinWorkerCount { get; init; }

    [JsonPropertyName("scaleInPolicy")]
    public required ScaleInPolicyUpdate ScaleInPolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("scaleOutPolicy")]
    public required ScaleOutPolicyUpdate ScaleOutPolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of tasks allocated to the connector during autoscaling operations. Must be at least equal to maxWorkerCount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxAutoscalingTaskCount")]
    public int? MaxAutoscalingTaskCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
