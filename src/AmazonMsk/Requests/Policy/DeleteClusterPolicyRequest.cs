namespace AmazonMsk.Requests.Policy;

/// <summary>
/// The inputs of the DeleteClusterPolicy operation.
/// </summary>
public sealed record DeleteClusterPolicyRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }
}
