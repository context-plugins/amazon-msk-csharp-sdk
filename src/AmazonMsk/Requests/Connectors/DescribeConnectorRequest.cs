namespace AmazonMsk.Requests.Connectors;

/// <summary>
/// The inputs of the DescribeConnector operation.
/// </summary>
public sealed record DescribeConnectorRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the connector that you want to describe.
    /// </summary>
    public required string ConnectorArn { get; init; }
}
