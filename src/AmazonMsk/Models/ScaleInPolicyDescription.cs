using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record ScaleInPolicyDescription
{
    /// <summary>
    /// Specifies the CPU utilization percentage threshold at which you want connector scale in to be triggered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cpuUtilizationPercentage")]
    public int? CpuUtilizationPercentage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
