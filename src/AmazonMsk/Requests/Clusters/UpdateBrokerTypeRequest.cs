using AmazonMsk.Models;

namespace AmazonMsk.Requests.Clusters;

/// <summary>
/// The inputs of the UpdateBrokerType operation.
/// </summary>
public sealed record UpdateBrokerTypeRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }

    public V1ClustersNodesTypeRequest? Body { get; init; }
}
