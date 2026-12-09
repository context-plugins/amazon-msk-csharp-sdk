namespace AmazonMsk.Requests.Clusters;

/// <summary>
/// The inputs of the DeleteCluster operation.
/// </summary>
public sealed record DeleteClusterRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }

    /// <summary>
    /// The current version of the MSK cluster.
    /// </summary>
    public string? CurrentVersion { get; init; }
}
