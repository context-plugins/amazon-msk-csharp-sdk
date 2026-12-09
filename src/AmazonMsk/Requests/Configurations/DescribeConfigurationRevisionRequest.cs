namespace AmazonMsk.Requests.Configurations;

/// <summary>
/// The inputs of the DescribeConfigurationRevision operation.
/// </summary>
public sealed record DescribeConfigurationRevisionRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies an MSK configuration and all of its revisions.
    /// </summary>
    public required string Arn { get; init; }

    /// <summary>
    /// A string that uniquely identifies a revision of an MSK configuration.
    /// </summary>
    public required int Revision { get; init; }
}
