using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record KafkaconnectKafkaClusterEncryptionInTransit
{
    /// <summary>
    /// The type of encryption in transit to the Apache Kafka cluster.
    /// </summary>
    [JsonPropertyName("encryptionType")]
    public required string EncryptionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
