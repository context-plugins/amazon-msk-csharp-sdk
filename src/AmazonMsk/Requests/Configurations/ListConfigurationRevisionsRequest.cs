namespace AmazonMsk.Requests.Configurations;

/// <summary>
/// The inputs of the ListConfigurationRevisions operation.
/// </summary>
public sealed record ListConfigurationRevisionsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies an MSK configuration and all of its revisions.
    /// </summary>
    public required string Arn { get; init; }

    /// <summary>
    /// The maximum number of results to return in the response. If there are more results, the response includes a NextToken parameter.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The paginated results marker. When the result of the operation is truncated, the call returns NextToken in the response. To get the next batch, provide this token in your next request.
    /// </summary>
    public string? NextToken { get; init; }
}
