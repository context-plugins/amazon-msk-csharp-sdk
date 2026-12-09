using AmazonMsk.Models;

namespace AmazonMsk.Requests.Clusters;

/// <summary>
/// The inputs of the UpdateClusterKafkaVersion operation.
/// </summary>
public sealed record UpdateClusterKafkaVersionRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster to be updated.
    /// </summary>
    public required string ClusterArn { get; init; }

    public V1ClustersVersionRequest? Body { get; init; }
}
