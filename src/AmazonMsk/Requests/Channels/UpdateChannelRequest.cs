using AmazonMsk.Models;

namespace AmazonMsk.Requests.Channels;

/// <summary>
/// The inputs of the UpdateChannel operation.
/// </summary>
public sealed record UpdateChannelRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the channel.
    /// </summary>
    public required string ChannelArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }

    public V1ClustersChannelsRequestUpdateChannel? Body { get; init; }
}
