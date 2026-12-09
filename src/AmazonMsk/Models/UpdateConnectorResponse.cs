using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record UpdateConnectorResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorArn")]
    public string? ConnectorArn { get; init; }

    /// <summary>
    /// The state of the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorState")]
    public string? ConnectorState { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the connector operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorOperationArn")]
    public string? ConnectorOperationArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
