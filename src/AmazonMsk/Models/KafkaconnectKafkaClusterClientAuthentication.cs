using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record KafkaconnectKafkaClusterClientAuthentication
{
    /// <summary>
    /// The type of client authentication used to connect to the Apache Kafka cluster. Value NONE means that no client authentication is used.
    /// </summary>
    [JsonPropertyName("authenticationType")]
    public required string AuthenticationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
