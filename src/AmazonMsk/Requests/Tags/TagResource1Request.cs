using AmazonMsk.Models;

namespace AmazonMsk.Requests.Tags;

/// <summary>
/// The inputs of the TagResource1 operation.
/// </summary>
public sealed record TagResource1Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource to which you want to attach tags.
    /// </summary>
    public required string ResourceArn { get; init; }

    public V1TagsRequestTagResource? Body { get; init; }
}
