using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record BrokerEbsVolumeInfo
{
    /// <summary>
    /// The ID of the broker to update.
    /// </summary>
    [JsonPropertyName("KafkaBrokerNodeId")]
    public required string KafkaBrokerNodeId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedThroughput")]
    public ProvisionedThroughput? ProvisionedThroughput { get; init; }

    /// <summary>
    /// Size of the EBS volume to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeSizeGB")]
    public int? VolumeSizeGb { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
