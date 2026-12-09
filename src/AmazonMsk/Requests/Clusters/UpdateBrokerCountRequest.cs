using AmazonMsk.Models;

namespace AmazonMsk.Requests.Clusters;

/// <summary>
/// The inputs of the UpdateBrokerCount operation.
/// </summary>
public sealed record UpdateBrokerCountRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }

    public V1ClustersNodesCountRequest? Body { get; init; }
}
