namespace AmazonMsk.Requests.Replication;

/// <summary>
/// The inputs of the ListReplicators operation.
/// </summary>
public sealed record ListReplicatorsRequest
{
    /// <summary>
    /// The maximum number of results to return in the response. If there are more results, the response includes a NextToken parameter.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If the response of ListReplicators is truncated, it returns a NextToken in the response. This NextToken should be sent in the subsequent request to ListReplicators.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Returns replicators starting with given name.
    /// </summary>
    public string? ReplicatorNameFilter { get; init; }
}
