using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record V1ClustersTopicsRequest
{
    /// <summary>
    /// The name of the topic to create.
    /// </summary>
    [JsonPropertyName("TopicName")]
    public required string TopicName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of partitions for the topic.
    /// </summary>
    [JsonPropertyName("PartitionCount")]
    public required int PartitionCount { get; init; }

    /// <summary>
    /// The replication factor for the topic.
    /// </summary>
    [JsonPropertyName("ReplicationFactor")]
    public required int ReplicationFactor { get; init; }

    /// <summary>
    /// Topic configurations encoded as a Base64 string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Configs")]
    public string? Configs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
