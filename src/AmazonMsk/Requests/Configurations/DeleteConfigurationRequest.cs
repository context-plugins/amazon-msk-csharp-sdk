namespace AmazonMsk.Requests.Configurations;

/// <summary>
/// The inputs of the DeleteConfiguration operation.
/// </summary>
public sealed record DeleteConfigurationRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies an MSK configuration.
    /// </summary>
    public required string Arn { get; init; }
}
