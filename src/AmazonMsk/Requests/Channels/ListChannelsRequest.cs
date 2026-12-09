namespace AmazonMsk.Requests.Channels;

/// <summary>
/// The inputs of the ListChannels operation.
/// </summary>
public sealed record ListChannelsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    public required string ClusterArn { get; init; }

    /// <summary>
    /// Maximum number of channels to return in a single response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If the response of ListChannels is truncated, it returns a nextToken in the response. This nextToken should be sent in the subsequent request to ListChannels.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Filters results to channels whose topic name matches the specified value.
    /// </summary>
    public string? TopicNameFilter { get; init; }
}
