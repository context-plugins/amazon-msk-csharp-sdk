using AmazonMsk.Models;

namespace AmazonMsk.Requests.Channels;

/// <summary>
/// The inputs of the CreateChannel operation.
/// </summary>
public sealed record CreateChannelRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }

    public V1ClustersChannelsRequest? Body { get; init; }
}
