using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record DeleteReplicatorResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the replicator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicatorArn")]
    public string? ReplicatorArn { get; init; }

    /// <summary>
    /// The state of the replicator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicatorState")]
    public ReplicatorStateDeleteReplicatorResponse? ReplicatorState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
