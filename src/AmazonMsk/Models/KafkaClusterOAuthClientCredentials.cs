using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record KafkaClusterOAuthClientCredentials
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Secrets Manager secret containing the OAuth client credentials.
    /// </summary>
    [JsonPropertyName("TokenRequestSecretArn")]
    public required string TokenRequestSecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
