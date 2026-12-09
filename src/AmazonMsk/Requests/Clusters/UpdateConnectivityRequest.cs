using AmazonMsk.Models;

namespace AmazonMsk.Requests.Clusters;

/// <summary>
/// The inputs of the UpdateConnectivity operation.
/// </summary>
public sealed record UpdateConnectivityRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the configuration.
    /// </summary>
    public required string ClusterArn { get; init; }

    public V1ClustersConnectivityRequest? Body { get; init; }
}
