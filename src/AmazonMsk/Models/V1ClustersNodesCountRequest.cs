using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record V1ClustersNodesCountRequest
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

    /// <summary>
    /// The number of broker nodes that you want the cluster to have after this operation completes successfully.
    /// </summary>
    [JsonPropertyName("TargetNumberOfBrokerNodes")]
    public required int TargetNumberOfBrokerNodes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
