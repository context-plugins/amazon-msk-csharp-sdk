using AmazonMsk.Models;

namespace AmazonMsk.Requests.Clusters;

/// <summary>
/// The inputs of the UpdateMonitoring operation.
/// </summary>
public sealed record UpdateMonitoringRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }

    public V1ClustersMonitoringRequest? Body { get; init; }
}
