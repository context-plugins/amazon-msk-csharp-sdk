using AmazonMsk.Models;

namespace AmazonMsk.Requests.Clusters;

/// <summary>
/// The inputs of the CreateCluster operation.
/// </summary>
public sealed record CreateClusterRequest
{
    public V1ClustersRequest? Body { get; init; }
}
