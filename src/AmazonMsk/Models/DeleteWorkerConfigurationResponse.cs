using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record DeleteWorkerConfigurationResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the worker configuration that you requested to delete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workerConfigurationArn")]
    public string? WorkerConfigurationArn { get; init; }

    /// <summary>
    /// The state of the worker configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workerConfigurationState")]
    public string? WorkerConfigurationState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
