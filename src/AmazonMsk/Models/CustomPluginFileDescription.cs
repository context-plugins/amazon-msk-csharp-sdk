using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record CustomPluginFileDescription
{
    /// <summary>
    /// The hex-encoded MD5 checksum of the custom plugin file. You can use it to validate the file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileMd5")]
    public string? FileMd5 { get; init; }

    /// <summary>
    /// The size in bytes of the custom plugin file. You can use it to validate the file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileSize")]
    public int? FileSize { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
