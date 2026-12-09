namespace AmazonMsk.Requests.CustomPlugins;

/// <summary>
/// The inputs of the ListCustomPlugins operation.
/// </summary>
public sealed record ListCustomPluginsRequest
{
    /// <summary>
    /// The maximum number of custom plugins to list in one response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If the response of a ListCustomPlugins operation is truncated, it will include a NextToken. Send this NextToken in a subsequent request to continue listing from where the previous operation left off.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Lists custom plugin names that start with the specified text string.
    /// </summary>
    public string? NamePrefix { get; init; }
}
