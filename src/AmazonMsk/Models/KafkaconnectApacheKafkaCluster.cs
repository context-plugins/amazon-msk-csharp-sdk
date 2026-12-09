using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record KafkaconnectApacheKafkaCluster
{
    /// <summary>
    /// The bootstrap servers of the cluster.
    /// </summary>
    [JsonPropertyName("bootstrapServers")]
    public required string BootstrapServers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("vpc")]
    public required Vpc Vpc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
