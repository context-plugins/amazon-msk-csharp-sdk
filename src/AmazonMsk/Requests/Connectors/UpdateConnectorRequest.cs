using AmazonMsk.Models;

namespace AmazonMsk.Requests.Connectors;

/// <summary>
/// The inputs of the UpdateConnector operation.
/// </summary>
public sealed record UpdateConnectorRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the connector that you want to update.
    /// </summary>
    public required string ConnectorArn { get; init; }

    /// <summary>
    /// The current version of the connector that you want to update.
    /// </summary>
    public required string CurrentVersion { get; init; }

    public V1ConnectorsRequestUpdateConnector? Body { get; init; }
}
