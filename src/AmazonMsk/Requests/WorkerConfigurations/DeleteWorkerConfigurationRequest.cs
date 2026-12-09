namespace AmazonMsk.Requests.WorkerConfigurations;

/// <summary>
/// The inputs of the DeleteWorkerConfiguration operation.
/// </summary>
public sealed record DeleteWorkerConfigurationRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the worker configuration that you want to delete.
    /// </summary>
    public required string WorkerConfigurationArn { get; init; }
}
