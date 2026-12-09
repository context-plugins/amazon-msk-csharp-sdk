using AmazonMsk.Models;

namespace AmazonMsk.Requests.Clusters;

/// <summary>
/// The inputs of the BatchDisassociateScramSecret operation.
/// </summary>
public sealed record BatchDisassociateScramSecretRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster to be updated.
    /// </summary>
    public required string ClusterArn { get; init; }

    public V1ClustersScramSecretsRequest? Body { get; init; }
}
