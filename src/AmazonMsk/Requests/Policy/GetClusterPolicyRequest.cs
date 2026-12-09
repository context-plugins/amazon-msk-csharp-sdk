namespace AmazonMsk.Requests.Policy;

/// <summary>
/// The inputs of the GetClusterPolicy operation.
/// </summary>
public sealed record GetClusterPolicyRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }
}
