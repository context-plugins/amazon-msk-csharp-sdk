using AmazonMsk.Models;

namespace AmazonMsk.Requests.Topics;

/// <summary>
/// The inputs of the UpdateTopic operation.
/// </summary>
public sealed record UpdateTopicRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }

    /// <summary>
    /// The name of the topic to update configuration for.
    /// </summary>
    public required string TopicName { get; init; }

    public V1ClustersTopicsRequestUpdateTopic? Body { get; init; }
}
