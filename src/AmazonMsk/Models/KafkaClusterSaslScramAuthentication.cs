using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record KafkaClusterSaslScramAuthentication
{
    /// <summary>
    /// The SASL/SCRAM authentication mechanism.
    /// </summary>
    [JsonPropertyName("Mechanism")]
    public required Mechanism Mechanism
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Secrets Manager secret.
    /// </summary>
    [JsonPropertyName("SecretArn")]
    public required string SecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
