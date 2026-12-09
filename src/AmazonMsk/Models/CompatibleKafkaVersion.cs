using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record CompatibleKafkaVersion
{
    /// <summary>
    /// An Apache Kafka version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceVersion")]
    public string? SourceVersion { get; init; }

    /// <summary>
    /// A list of Apache Kafka versions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetVersions")]
    public IReadOnlyList<string>? TargetVersions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CompatibleKafkaVersion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceVersion.ValueEquals(other.SourceVersion)
            && TargetVersions.ValueEquals(other.TargetVersions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceVersion);
        hash.AddValue(TargetVersions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
