namespace AmazonMsk.Requests.CustomPlugins;

/// <summary>
/// The inputs of the DeleteCustomPlugin operation.
/// </summary>
public sealed record DeleteCustomPluginRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the custom plugin that you want to delete.
    /// </summary>
    public required string CustomPluginArn { get; init; }
}
