using AmazonMsk.Models;

namespace AmazonMsk.Requests.Operations;

/// <summary>
/// The inputs of the UpdateRebalancing operation.
/// </summary>
public sealed record UpdateRebalancingRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }

    public V1ClustersRebalancingRequest? Body { get; init; }
}
