namespace AmazonMsk.Requests.WorkerConfigurations;

/// <summary>
/// The inputs of the ListWorkerConfigurations operation.
/// </summary>
public sealed record ListWorkerConfigurationsRequest
{
    /// <summary>
    /// The maximum number of worker configurations to list in one response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If the response of a ListWorkerConfigurations operation is truncated, it will include a NextToken. Send this NextToken in a subsequent request to continue listing from where the previous operation left off.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Lists worker configuration names that start with the specified text string.
    /// </summary>
    public string? NamePrefix { get; init; }
}
