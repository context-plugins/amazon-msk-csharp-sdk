namespace AmazonMsk.Requests.Connectors;

/// <summary>
/// The inputs of the ListConnectors operation.
/// </summary>
public sealed record ListConnectorsRequest
{
    /// <summary>
    /// The name prefix that you want to use to search for and list connectors.
    /// </summary>
    public string? ConnectorNamePrefix { get; init; }

    /// <summary>
    /// The maximum number of connectors to list in one response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If the response of a ListConnectors operation is truncated, it will include a NextToken. Send this NextToken in a subsequent request to continue listing from where the previous operation left off.
    /// </summary>
    public string? NextToken { get; init; }
}
