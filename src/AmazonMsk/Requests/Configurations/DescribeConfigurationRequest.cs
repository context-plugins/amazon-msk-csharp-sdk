namespace AmazonMsk.Requests.Configurations;

/// <summary>
/// The inputs of the DescribeConfiguration operation.
/// </summary>
public sealed record DescribeConfigurationRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies an MSK configuration and all of its revisions.
    /// </summary>
    public required string Arn { get; init; }
}
