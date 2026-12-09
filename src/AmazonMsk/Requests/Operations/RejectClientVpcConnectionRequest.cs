using AmazonMsk.Models;

namespace AmazonMsk.Requests.Operations;

/// <summary>
/// The inputs of the RejectClientVpcConnection operation.
/// </summary>
public sealed record RejectClientVpcConnectionRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }

    public V1ClustersClientVpcConnectionRequest? Body { get; init; }
}
