using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record CustomPluginUpdate
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the custom plugin.
    /// </summary>
    [JsonPropertyName("customPluginArn")]
    public required string CustomPluginArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The revision of the custom plugin.
    /// </summary>
    [JsonPropertyName("revision")]
    public required int Revision { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
