using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record FirehoseLogDeliveryDescription
{
    /// <summary>
    /// The name of the Kinesis Data Firehose delivery stream that is the destination for log delivery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deliveryStream")]
    public string? DeliveryStream { get; init; }

    /// <summary>
    /// Specifies whether connector logs get delivered to Amazon Kinesis Data Firehose.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
