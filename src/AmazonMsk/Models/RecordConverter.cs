using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record RecordConverter
{
    /// <summary>
    /// The deserialization format applied to Apache Kafka record values.
    /// </summary>
    [JsonPropertyName("ValueConverter")]
    public required ValueConverter ValueConverter
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
