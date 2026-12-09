using AmazonMsk.Models;

namespace AmazonMsk.Requests.Configurations;

/// <summary>
/// The inputs of the UpdateClusterConfiguration2 operation.
/// </summary>
public sealed record UpdateClusterConfiguration2Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }

    public V1ClustersConfigurationRequest? Body { get; init; }
}
