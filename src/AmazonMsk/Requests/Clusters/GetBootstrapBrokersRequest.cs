namespace AmazonMsk.Requests.Clusters;

/// <summary>
/// The inputs of the GetBootstrapBrokers operation.
/// </summary>
public sealed record GetBootstrapBrokersRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }
}
