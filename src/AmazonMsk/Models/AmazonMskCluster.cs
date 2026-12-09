using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record AmazonMskCluster
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of an Amazon MSK cluster.
    /// </summary>
    [JsonPropertyName("MskClusterArn")]
    public required string MskClusterArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
