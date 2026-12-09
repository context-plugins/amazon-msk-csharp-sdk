using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record ScaleOutPolicyDescription
{
    /// <summary>
    /// The CPU utilization percentage threshold at which you want connector scale out to be triggered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cpuUtilizationPercentage")]
    public int? CpuUtilizationPercentage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
