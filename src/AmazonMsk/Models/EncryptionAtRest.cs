using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record EncryptionAtRest
{
    /// <summary>
    /// The ARN of the AWS KMS key for encrypting data at rest. If you don't specify a KMS key, MSK creates one for you and uses it.
    /// </summary>
    [JsonPropertyName("DataVolumeKMSKeyId")]
    public required string DataVolumeKmsKeyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
