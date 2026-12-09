using AmazonMsk.Models;

namespace AmazonMsk.Requests.Clusters;

/// <summary>
/// The inputs of the CreateClusterV2 operation.
/// </summary>
public sealed record CreateClusterV2Request
{
    public ApiV2ClustersRequest? Body { get; init; }
}
