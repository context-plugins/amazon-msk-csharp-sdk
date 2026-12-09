using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record DeleteCustomPluginResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the custom plugin that you requested to delete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customPluginArn")]
    public string? CustomPluginArn { get; init; }

    /// <summary>
    /// The state of the custom plugin.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customPluginState")]
    public string? CustomPluginState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
