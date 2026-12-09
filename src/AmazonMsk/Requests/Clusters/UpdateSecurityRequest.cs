using AmazonMsk.Models;

namespace AmazonMsk.Requests.Clusters;

/// <summary>
/// The inputs of the UpdateSecurity operation.
/// </summary>
public sealed record UpdateSecurityRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }

    public V1ClustersSecurityRequest? Body { get; init; }
}
