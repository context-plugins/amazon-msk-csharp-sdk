using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record WorkerConfigurationUpdate
{
    /// <summary>
    /// The revision of the worker configuration.
    /// </summary>
    [JsonPropertyName("revision")]
    public required int Revision { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the worker configuration.
    /// </summary>
    [JsonPropertyName("workerConfigurationArn")]
    public required string WorkerConfigurationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
