using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record ReplicationInfo
{
    [JsonPropertyName("ConsumerGroupReplication")]
    public required ConsumerGroupReplication ConsumerGroupReplication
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
    /// The compression type to use when producing records to target cluster.
    /// </summary>
    [JsonPropertyName("TargetCompressionType")]
    public required TargetCompressionType TargetCompressionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    [JsonPropertyName("TopicReplication")]
    public required TopicReplication TopicReplication
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
