using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record CreateReplicatorResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the replicator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicatorArn")]
    public string? ReplicatorArn { get; init; }

    /// <summary>
    /// Name of the replicator provided by the customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicatorName")]
    public string? ReplicatorName { get; init; }

    /// <summary>
    /// State of the replicator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicatorState")]
    public ReplicatorState? ReplicatorState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
