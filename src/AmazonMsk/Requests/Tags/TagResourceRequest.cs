using AmazonMsk.Models;

namespace AmazonMsk.Requests.Tags;

/// <summary>
/// The inputs of the TagResource operation.
/// </summary>
public sealed record TagResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the resource that's associated with the tags.
    /// </summary>
    public required string ResourceArn { get; init; }

    public V1TagsRequest? Body { get; init; }
}
