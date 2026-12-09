using System.Collections.Generic;

namespace AmazonMsk.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource1 operation.
/// </summary>
public sealed record UntagResource1Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource from which you want to remove tags.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The keys of the tags that you want to remove from the resource.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
