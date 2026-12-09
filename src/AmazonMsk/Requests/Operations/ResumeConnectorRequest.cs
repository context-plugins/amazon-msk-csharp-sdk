namespace AmazonMsk.Requests.Operations;

/// <summary>
/// The inputs of the ResumeConnector operation.
/// </summary>
public sealed record ResumeConnectorRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the connector that you want to resume.
    /// </summary>
    public required string ConnectorArn { get; init; }
}
