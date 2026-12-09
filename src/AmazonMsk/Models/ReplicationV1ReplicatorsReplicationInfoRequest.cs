using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record ReplicationV1ReplicatorsReplicationInfoRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConsumerGroupReplication")]
    public ConsumerGroupReplicationUpdate? ConsumerGroupReplication { get; init; }

    /// <summary>
    /// Current replicator version.
    /// </summary>
    [JsonPropertyName("CurrentVersion")]
    public required string CurrentVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the source Kafka cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceKafkaClusterArn")]
    public string? SourceKafkaClusterArn { get; init; }

    /// <summary>
    /// The ID of the source Kafka cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceKafkaClusterId")]
    public string? SourceKafkaClusterId { get; init; }

    /// <summary>
    /// The ARN of the target Kafka cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetKafkaClusterArn")]
    public string? TargetKafkaClusterArn { get; init; }

    /// <summary>
    /// The ID of the target Kafka cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetKafkaClusterId")]
    public string? TargetKafkaClusterId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TopicReplication")]
    public TopicReplicationUpdate? TopicReplication { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogDelivery")]
    public LogDelivery? LogDelivery { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
