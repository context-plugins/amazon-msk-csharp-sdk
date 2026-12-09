using AmazonMsk.Models;

namespace AmazonMsk.Requests.Clusters;

/// <summary>
/// The inputs of the RebootBroker operation.
/// </summary>
public sealed record RebootBrokerRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster to be updated.
    /// </summary>
    public required string ClusterArn { get; init; }

    public V1ClustersRebootBrokerRequest? Body { get; init; }
}
