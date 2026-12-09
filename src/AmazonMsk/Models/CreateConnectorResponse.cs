using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record CreateConnectorResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that Amazon assigned to the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorArn")]
    public string? ConnectorArn { get; init; }

    /// <summary>
    /// The name of the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorName")]
    public string? ConnectorName { get; init; }

    /// <summary>
    /// The state of the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorState")]
    public string? ConnectorState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
