using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record KafkaClusterSaslOAuthBearerAuthentication
{
    /// <summary>
    /// The HTTPS URL of the OAuth token endpoint that vends OAuth Bearer tokens per RFC 6749.
    /// </summary>
    [JsonPropertyName("TokenEndpointUrl")]
    public required string TokenEndpointUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientCredentials")]
    public KafkaClusterOAuthClientCredentials? ClientCredentials { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IamJwtBearer")]
    public KafkaClusterOAuthIamJwtBearer? IamJwtBearer { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientCredentialsAssertion")]
    public KafkaClusterOAuthClientCredentialsAssertion? ClientCredentialsAssertion { get; init; }

    /// <summary>
    /// How client credentials are sent to the identity provider. Valid values are POST, BASIC, or NONE.
    /// </summary>
    [JsonPropertyName("TokenEndpointAuthenticationMethod")]
    public required TokenEndpointAuthenticationMethod TokenEndpointAuthenticationMethod
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// OAuth scope to request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Scope")]
    public string? Scope { get; init; }

    /// <summary>
    /// Secrets Manager ARN containing a custom CA certificate for the identity provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TokenEndpointTlsCertificateArn")]
    public string? TokenEndpointTlsCertificateArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
