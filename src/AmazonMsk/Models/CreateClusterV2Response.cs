using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record CreateClusterV2Response
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterArn")]
    public string? ClusterArn { get; init; }

    /// <summary>
    /// The name of the MSK cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterName")]
    public string? ClusterName { get; init; }

    /// <summary>
    /// The state of the cluster. The possible states are ACTIVE, CREATING, DELETING, FAILED, HEALING, MAINTENANCE, REBOOTING_BROKER, and UPDATING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public State? State { get; init; }

    /// <summary>
    /// The type of the cluster. The possible states are PROVISIONED or SERVERLESS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterType")]
    public ClusterTypeCreateClusterV2Response? ClusterType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
