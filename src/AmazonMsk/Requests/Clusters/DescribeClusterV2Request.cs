namespace AmazonMsk.Requests.Clusters;

/// <summary>
/// The inputs of the DescribeClusterV2 operation.
/// </summary>
public sealed record DescribeClusterV2Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }
}
