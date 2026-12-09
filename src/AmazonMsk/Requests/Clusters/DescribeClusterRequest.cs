namespace AmazonMsk.Requests.Clusters;

/// <summary>
/// The inputs of the DescribeCluster operation.
/// </summary>
public sealed record DescribeClusterRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }
}
