using AmazonMsk.Models;

namespace AmazonMsk.Requests.Configurations;

/// <summary>
/// The inputs of the CreateConfiguration operation.
/// </summary>
public sealed record CreateConfigurationRequest
{
    public V1ConfigurationsRequest? Body { get; init; }
}
