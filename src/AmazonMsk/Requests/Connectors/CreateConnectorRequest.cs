using AmazonMsk.Models;

namespace AmazonMsk.Requests.Connectors;

/// <summary>
/// The inputs of the CreateConnector operation.
/// </summary>
public sealed record CreateConnectorRequest
{
    public V1ConnectorsRequest? Body { get; init; }
}
