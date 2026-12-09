namespace AmazonMsk.Requests.Operations;

/// <summary>
/// The inputs of the ListConnectorOperations operation.
/// </summary>
public sealed record ListConnectorOperationsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the connector for which to list operations.
    /// </summary>
    public required string ConnectorArn { get; init; }

    /// <summary>
    /// Maximum number of connector operations to fetch in one get request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If the response is truncated, it includes a NextToken. Send this NextToken in a subsequent request to continue listing from where it left off.
    /// </summary>
    public string? NextToken { get; init; }
}
