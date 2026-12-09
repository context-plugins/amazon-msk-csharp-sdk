using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record V1ClustersPolicyRequest
{
    /// <summary>
    /// The policy version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentVersion")]
    public string? CurrentVersion { get; init; }

    /// <summary>
    /// The policy.
    /// </summary>
    [JsonPropertyName("Policy")]
    public required string Policy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
