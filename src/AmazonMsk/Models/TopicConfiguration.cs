using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record TopicConfiguration
{
    [JsonPropertyName("RecordConverter")]
    public required RecordConverter RecordConverter
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecordSchema")]
    public RecordSchema? RecordSchema { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the topic.
    /// </summary>
    [JsonPropertyName("TopicArn")]
    public required string TopicArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
