using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record S3Storage
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the destination Amazon S3 bucket.
    /// </summary>
    [JsonPropertyName("BucketArn")]
    public required string BucketArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The compression codec applied to delivered Amazon S3 objects.
    /// </summary>
    [JsonPropertyName("CompressionType")]
    public required CompressionTypeS3Storage CompressionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional prefix prepended to every Amazon S3 object key written by the channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputPrefix")]
    public string? OutputPrefix { get; init; }

    /// <summary>
    /// An optional template that controls the Amazon S3 object key for each delivered record. Supports the placeholders !{partition-id}, !{sequence-number}, and !{kafka-offset}.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputKeyTemplate")]
    public string? OutputKeyTemplate { get; init; }

    /// <summary>
    /// The Amazon S3 storage class for delivered objects.
    /// </summary>
    [JsonPropertyName("StorageClass")]
    public required StorageClass StorageClass
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional 12-digit AWS account ID expected to own the Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpectedBucketOwner")]
    public string? ExpectedBucketOwner { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
