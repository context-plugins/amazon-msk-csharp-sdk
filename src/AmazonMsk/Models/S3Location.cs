using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record S3Location
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of an S3 bucket.
    /// </summary>
    [JsonPropertyName("bucketArn")]
    public required string BucketArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The file key for an object in an S3 bucket.
    /// </summary>
    [JsonPropertyName("fileKey")]
    public required string FileKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of an object in an S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectVersion")]
    public string? ObjectVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
