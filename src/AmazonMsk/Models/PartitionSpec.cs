using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record PartitionSpec
{
    /// <summary>
    /// The partitioning strategy applied to records written to the table.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("PartitionStrategy")]
    public string PartitionStrategy { get; private init; } = "TIME_HOUR";

    /// <summary>
    /// The source columns used by the partitioning strategy. For TIME_HOUR, must contain exactly one source column whose value is a timestamp.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceList")]
    public IReadOnlyList<PartitionSource>? SourceList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PartitionSpec? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PartitionStrategy.ValueEquals(other.PartitionStrategy)
            && SourceList.ValueEquals(other.SourceList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PartitionStrategy);
        hash.AddValue(SourceList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
