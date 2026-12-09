namespace AmazonMsk.Requests.CustomPlugins;

/// <summary>
/// The inputs of the DescribeCustomPlugin operation.
/// </summary>
public sealed record DescribeCustomPluginRequest
{
    /// <summary>
    /// Returns information about a custom plugin.
    /// </summary>
    public required string CustomPluginArn { get; init; }
}
