namespace AmazonMsk.Requests.Clusters;

/// <summary>
/// The inputs of the ListClusters operation.
/// </summary>
public sealed record ListClustersRequest
{
    /// <summary>
    /// Specify a prefix of the name of the clusters that you want to list. The service lists all the clusters whose names start with this prefix.
    /// </summary>
    public string? ClusterNameFilter { get; init; }

    /// <summary>
    /// The maximum number of results to return in the response. If there are more results, the response includes a NextToken parameter.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The paginated results marker. When the result of the operation is truncated, the call returns NextToken in the response. To get the next batch, provide this token in your next request.
    /// </summary>
    public string? NextToken { get; init; }
}
