namespace AmazonMsk.Requests.Replication;

/// <summary>
/// The inputs of the DescribeReplicator operation.
/// </summary>
public sealed record DescribeReplicatorRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the replicator to be described.
    /// </summary>
    public required string ReplicatorArn { get; init; }
}
