using AmazonMsk.Models;

namespace AmazonMsk.Requests.CustomPlugins;

/// <summary>
/// The inputs of the CreateCustomPlugin operation.
/// </summary>
public sealed record CreateCustomPluginRequest
{
    public V1CustomPluginsRequest? Body { get; init; }
}
