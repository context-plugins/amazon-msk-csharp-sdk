namespace AmazonMsk.Requests.Topics;

/// <summary>
/// The inputs of the DeleteTopic operation.
/// </summary>
public sealed record DeleteTopicRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }

    /// <summary>
    /// The name of the topic to delete.
    /// </summary>
    public required string TopicName { get; init; }
}
