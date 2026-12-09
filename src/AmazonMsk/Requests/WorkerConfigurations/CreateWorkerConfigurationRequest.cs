using AmazonMsk.Models;

namespace AmazonMsk.Requests.WorkerConfigurations;

/// <summary>
/// The inputs of the CreateWorkerConfiguration operation.
/// </summary>
public sealed record CreateWorkerConfigurationRequest
{
    public V1WorkerConfigurationsRequest? Body { get; init; }
}
