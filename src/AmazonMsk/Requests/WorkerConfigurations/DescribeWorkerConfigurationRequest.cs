namespace AmazonMsk.Requests.WorkerConfigurations;

/// <summary>
/// The inputs of the DescribeWorkerConfiguration operation.
/// </summary>
public sealed record DescribeWorkerConfigurationRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the worker configuration that you want to get information about.
    /// </summary>
    public required string WorkerConfigurationArn { get; init; }
}
