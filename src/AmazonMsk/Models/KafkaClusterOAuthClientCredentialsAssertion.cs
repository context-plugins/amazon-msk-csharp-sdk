using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record KafkaClusterOAuthClientCredentialsAssertion
{
    /// <summary>
    /// The audience for the JWT client assertion.
    /// </summary>
    [JsonPropertyName("Audience")]
    public required string Audience
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The signing algorithm for the JWT client assertion.
    /// </summary>
    [JsonPropertyName("SigningAlgorithm")]
    public required SigningAlgorithmKafkaClusterOAuthClientCredentialsAssertion SigningAlgorithm
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Secrets Manager secret containing the signing key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TokenRequestSecretArn")]
    public string? TokenRequestSecretArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
