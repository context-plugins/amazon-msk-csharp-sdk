using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record ReplicationInfoSummary
{
    /// <summary>
    /// The alias of the source Kafka cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceKafkaClusterAlias")]
    public string? SourceKafkaClusterAlias { get; init; }

    /// <summary>
    /// The alias of the target Kafka cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetKafkaClusterAlias")]
    public string? TargetKafkaClusterAlias { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
