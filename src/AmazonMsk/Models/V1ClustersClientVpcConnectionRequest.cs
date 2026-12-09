using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record V1ClustersClientVpcConnectionRequest
{
    /// <summary>
    /// The VPC connection ARN.
    /// </summary>
    [JsonPropertyName("VpcConnectionArn")]
    public required string VpcConnectionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
