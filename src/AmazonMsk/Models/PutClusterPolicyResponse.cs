using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record PutClusterPolicyResponse
{
    /// <summary>
    /// The policy version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentVersion")]
    public string? CurrentVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
