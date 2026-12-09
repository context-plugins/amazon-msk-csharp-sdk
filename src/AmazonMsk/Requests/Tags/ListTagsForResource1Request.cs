namespace AmazonMsk.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource1 operation.
/// </summary>
public sealed record ListTagsForResource1Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource for which you want to list all attached tags.
    /// </summary>
    public required string ResourceArn { get; init; }
}
