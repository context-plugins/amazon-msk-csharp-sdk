namespace AmazonMsk.Requests.Operations;

/// <summary>
/// The inputs of the RestartConnector operation.
/// </summary>
public sealed record RestartConnectorRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the connector that you want to restart.
    /// </summary>
    public required string ConnectorArn { get; init; }

    /// <summary>
    /// Specifies whether to restart only the connector's failed tasks. If true, the operation restarts only the tasks that are currently in a failed state, and healthy tasks continue running. If false or not specified, the operation restarts the connector and all of its tasks.
    /// </summary>
    public bool? OnlyFailedTasks { get; init; }
}
