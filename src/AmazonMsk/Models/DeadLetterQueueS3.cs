using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record DeadLetterQueueS3
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the dead-letter Amazon S3 bucket.
    /// </summary>
    [JsonPropertyName("BucketArn")]
    public required string BucketArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional prefix prepended to every dead-letter Amazon S3 object key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorOutputPrefix")]
    public string? ErrorOutputPrefix { get; init; }

    /// <summary>
    /// Optional 12-digit AWS account ID expected to own the dead-letter Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpectedBucketOwner")]
    public string? ExpectedBucketOwner { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
