namespace AmazonMsk.Requests.Topics;

/// <summary>
/// The inputs of the DescribeTopic operation.
/// </summary>
public sealed record DescribeTopicRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }

    /// <summary>
    /// The Kafka topic name that uniquely identifies the topic.
    /// </summary>
    public required string TopicName { get; init; }
}
