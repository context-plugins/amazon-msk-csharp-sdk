using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record KafkaClusterEncryptionInTransit
{
    /// <summary>
    /// The type of encryption in transit to the Apache Kafka cluster.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("EncryptionType")]
    public string EncryptionType { get; private init; } = "TLS";

    /// <summary>
    /// The root CA certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RootCaCertificate")]
    public string? RootCaCertificate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
