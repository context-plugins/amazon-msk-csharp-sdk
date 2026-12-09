using AmazonMsk.Models;

namespace AmazonMsk.Requests.Clusters;

/// <summary>
/// The inputs of the BatchAssociateScramSecret operation.
/// </summary>
public sealed record BatchAssociateScramSecretRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster to be updated.
    /// </summary>
    public required string ClusterArn { get; init; }

    public V1ClustersScramSecretsRequest? Body { get; init; }
}
