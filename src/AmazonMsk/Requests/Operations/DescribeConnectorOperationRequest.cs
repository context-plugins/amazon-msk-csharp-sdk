namespace AmazonMsk.Requests.Operations;

/// <summary>
/// The inputs of the DescribeConnectorOperation operation.
/// </summary>
public sealed record DescribeConnectorOperationRequest
{
    /// <summary>
    /// ARN of the connector operation to be described.
    /// </summary>
    public required string ConnectorOperationArn { get; init; }
}
