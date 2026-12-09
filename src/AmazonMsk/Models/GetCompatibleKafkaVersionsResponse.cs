using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record GetCompatibleKafkaVersionsResponse
{
    /// <summary>
    /// A list of CompatibleKafkaVersion objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompatibleKafkaVersions")]
    public IReadOnlyList<CompatibleKafkaVersion>? CompatibleKafkaVersions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetCompatibleKafkaVersionsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CompatibleKafkaVersions.ValueEquals(other.CompatibleKafkaVersions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CompatibleKafkaVersions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
