using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record KafkaconnectKafkaCluster
{
    [JsonPropertyName("apacheKafkaCluster")]
    public required KafkaconnectApacheKafkaCluster ApacheKafkaCluster
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
