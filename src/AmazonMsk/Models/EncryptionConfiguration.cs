using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record EncryptionConfiguration
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the AWS KMS key used to encrypt the data.
    /// </summary>
    [JsonPropertyName("KmsKeyArn")]
    public required string KmsKeyArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
