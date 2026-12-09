namespace AmazonMsk.Requests.Operations;

/// <summary>
/// The inputs of the ListClusterOperationsV2 operation.
/// </summary>
public sealed record ListClusterOperationsV2Request
{
    /// <summary>
    /// The arn of the cluster whose operations are being requested.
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
