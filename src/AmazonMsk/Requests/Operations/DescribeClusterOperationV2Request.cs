namespace AmazonMsk.Requests.Operations;

/// <summary>
/// The inputs of the DescribeClusterOperationV2 operation.
/// </summary>
public sealed record DescribeClusterOperationV2Request
{
    /// <summary>
    /// ARN of the cluster operation to describe.
    /// </summary>
    public required string ClusterOperationArn { get; init; }
}
