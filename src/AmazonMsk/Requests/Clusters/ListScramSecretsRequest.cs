namespace AmazonMsk.Requests.Clusters;

/// <summary>
/// The inputs of the ListScramSecrets operation.
/// </summary>
public sealed record ListScramSecretsRequest
{
    /// <summary>
    /// The arn of the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }

    /// <summary>
    /// The maxResults of the query.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The nextToken of the query.
    /// </summary>
    public string? NextToken { get; init; }
}
