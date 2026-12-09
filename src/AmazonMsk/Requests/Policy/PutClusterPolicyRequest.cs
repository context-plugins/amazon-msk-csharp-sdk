using AmazonMsk.Models;

namespace AmazonMsk.Requests.Policy;

/// <summary>
/// The inputs of the PutClusterPolicy operation.
/// </summary>
public sealed record PutClusterPolicyRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }

    public V1ClustersPolicyRequest? Body { get; init; }
}
