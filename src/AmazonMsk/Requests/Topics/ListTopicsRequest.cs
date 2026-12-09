namespace AmazonMsk.Requests.Topics;

/// <summary>
/// The inputs of the ListTopics operation.
/// </summary>
public sealed record ListTopicsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }

    /// <summary>
    /// The maximum number of results to return in the response. If there are more results, the response includes a NextToken parameter.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The paginated results marker. When the result of the operation is truncated, the call returns NextToken in the response. To get the next batch, provide this token in your next request.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Returns topics starting with given name.
    /// </summary>
    public string? TopicNameFilter { get; init; }
}
