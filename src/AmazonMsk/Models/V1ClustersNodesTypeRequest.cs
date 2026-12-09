using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record V1ClustersNodesTypeRequest
{
    /// <summary>
    /// The cluster version that you want to change. After this operation completes successfully, the cluster will have a new version.
    /// </summary>
    [JsonPropertyName("CurrentVersion")]
    public required string CurrentVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon MSK broker type that you want all of the brokers in this cluster to be.
    /// </summary>
    [JsonPropertyName("TargetInstanceType")]
    public required string TargetInstanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
