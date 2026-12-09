using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record CreateTopicResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the topic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TopicArn")]
    public string? TopicArn { get; init; }

    /// <summary>
    /// The name of the topic that was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TopicName")]
    public string? TopicName { get; init; }

    /// <summary>
    /// The status of the topic creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusManagedStreamingForKafkaTopicsApi? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
