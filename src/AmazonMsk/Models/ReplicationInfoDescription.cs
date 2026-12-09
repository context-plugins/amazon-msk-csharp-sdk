using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record ReplicationInfoDescription
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConsumerGroupReplication")]
    public ConsumerGroupReplication? ConsumerGroupReplication { get; init; }

    /// <summary>
    /// The alias of the source Kafka cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceKafkaClusterAlias")]
    public string? SourceKafkaClusterAlias { get; init; }

    /// <summary>
    /// The compression type to use when producing records to target cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetCompressionType")]
    public TargetCompressionType? TargetCompressionType { get; init; }

    /// <summary>
    /// The alias of the target Kafka cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetKafkaClusterAlias")]
    public string? TargetKafkaClusterAlias { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TopicReplication")]
    public TopicReplication? TopicReplication { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
