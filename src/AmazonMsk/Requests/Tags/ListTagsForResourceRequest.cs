namespace AmazonMsk.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the resource that's associated with the tags.
    /// </summary>
    public required string ResourceArn { get; init; }
}
