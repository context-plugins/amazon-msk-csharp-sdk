using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record CreateChannelResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the channel.
    /// </summary>
    [JsonPropertyName("ChannelArn")]
    public required string ChannelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterOperationArn")]
    public string? ClusterOperationArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
