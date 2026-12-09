namespace AmazonMsk.Requests.Connectors;

/// <summary>
/// The inputs of the DeleteConnector operation.
/// </summary>
public sealed record DeleteConnectorRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the connector that you want to delete.
    /// </summary>
    public required string ConnectorArn { get; init; }

    /// <summary>
    /// The current version of the connector that you want to delete.
    /// </summary>
    public string? CurrentVersion { get; init; }
}
