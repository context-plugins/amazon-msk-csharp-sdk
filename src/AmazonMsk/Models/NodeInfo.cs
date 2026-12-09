using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record NodeInfo
{
    /// <summary>
    /// The start time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddedToClusterTime")]
    public string? AddedToClusterTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BrokerNodeInfo")]
    public BrokerNodeInfo? BrokerNodeInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ControllerNodeInfo")]
    public ControllerNodeInfo? ControllerNodeInfo { get; init; }

    /// <summary>
    /// The instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public string? InstanceType { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeARN")]
    public string? NodeArn { get; init; }

    /// <summary>
    /// The node type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeType")]
    public NodeType? NodeType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZookeeperNodeInfo")]
    public ZookeeperNodeInfo? ZookeeperNodeInfo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
