namespace AmazonMsk.Requests.Channels;

/// <summary>
/// The inputs of the DeleteChannel operation.
/// </summary>
public sealed record DeleteChannelRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the channel.
    /// </summary>
    public required string ChannelArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }
}
