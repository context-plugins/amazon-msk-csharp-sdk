using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record KafkaClusterSummary
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmazonMskCluster")]
    public AmazonMskCluster? AmazonMskCluster { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApacheKafkaCluster")]
    public ApacheKafkaCluster? ApacheKafkaCluster { get; init; }

    /// <summary>
    /// The alias of the Kafka cluster. Used to prefix names of replicated topics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KafkaClusterAlias")]
    public string? KafkaClusterAlias { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
