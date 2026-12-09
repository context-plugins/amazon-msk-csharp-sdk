using AmazonMsk.Models;

namespace AmazonMsk.Requests.Clusters;

/// <summary>
/// The inputs of the UpdateStorage operation.
/// </summary>
public sealed record UpdateStorageRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster to be updated.
    /// </summary>
    public required string ClusterArn { get; init; }

    public V1ClustersStorageRequest? Body { get; init; }
}
