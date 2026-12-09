using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record ScaleOutPolicyUpdate
{
    /// <summary>
    /// The target CPU utilization percentage threshold at which you want connector scale out to be triggered.
    /// </summary>
    [JsonPropertyName("cpuUtilizationPercentage")]
    public required int CpuUtilizationPercentage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
