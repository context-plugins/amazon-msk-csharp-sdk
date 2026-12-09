using AmazonMsk.Models;

namespace AmazonMsk.Requests.Topics;

/// <summary>
/// The inputs of the CreateTopic operation.
/// </summary>
public sealed record CreateTopicRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }

    public V1ClustersTopicsRequest? Body { get; init; }
}
