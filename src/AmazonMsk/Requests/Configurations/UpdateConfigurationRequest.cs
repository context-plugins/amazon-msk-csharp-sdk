using AmazonMsk.Models;

namespace AmazonMsk.Requests.Configurations;

/// <summary>
/// The inputs of the UpdateConfiguration operation.
/// </summary>
public sealed record UpdateConfigurationRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the configuration.
    /// </summary>
    public required string Arn { get; init; }

    public V1ConfigurationsRequestUpdateConfiguration? Body { get; init; }
}
