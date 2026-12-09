using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record ApacheKafkaCluster
{
    /// <summary>
    /// The ID of the Apache Kafka cluster.
    /// </summary>
    [JsonPropertyName("ApacheKafkaClusterId")]
    public required string ApacheKafkaClusterId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The bootstrap broker string of the Apache Kafka cluster.
    /// </summary>
    [JsonPropertyName("BootstrapBrokerString")]
    public required string BootstrapBrokerString
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
