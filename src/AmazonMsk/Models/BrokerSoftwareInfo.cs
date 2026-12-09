using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record BrokerSoftwareInfo
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the configuration used for the cluster. This field isn't visible in this preview release.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigurationArn")]
    public string? ConfigurationArn { get; init; }

    /// <summary>
    /// The revision of the configuration to use. This field isn't visible in this preview release.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigurationRevision")]
    public int? ConfigurationRevision { get; init; }

    /// <summary>
    /// The version of Apache Kafka.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KafkaVersion")]
    public string? KafkaVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
