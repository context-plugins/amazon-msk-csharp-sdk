using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record V1ClustersStorageRequest
{
    /// <summary>
    /// The version of cluster to update from. A successful operation will then generate a new version.
    /// </summary>
    [JsonPropertyName("CurrentVersion")]
    public required string CurrentVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedThroughput")]
    public ProvisionedThroughput? ProvisionedThroughput { get; init; }

    /// <summary>
    /// Controls storage mode for supported storage tiers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageMode")]
    public StorageModeV1ClustersStorageRequest? StorageMode { get; init; }

    /// <summary>
    /// size of the EBS volume to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeSizeGB")]
    public int? VolumeSizeGb { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
