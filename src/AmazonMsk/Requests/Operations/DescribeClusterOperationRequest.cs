namespace AmazonMsk.Requests.Operations;

/// <summary>
/// The inputs of the DescribeClusterOperation operation.
/// </summary>
public sealed record DescribeClusterOperationRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the MSK cluster operation.
    /// </summary>
    public required string ClusterOperationArn { get; init; }
}
