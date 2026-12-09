using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record TopicPartitionInfo
{
    /// <summary>
    /// The partition ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Partition")]
    public int? Partition { get; init; }

    /// <summary>
    /// The leader broker ID for the partition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Leader")]
    public int? Leader { get; init; }

    /// <summary>
    /// The list of replica broker IDs for the partition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Replicas")]
    public IReadOnlyList<int>? Replicas { get; init; }

    /// <summary>
    /// The list of in-sync replica broker IDs for the partition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Isr")]
    public IReadOnlyList<int>? Isr { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TopicPartitionInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Partition.ValueEquals(other.Partition)
            && Leader.ValueEquals(other.Leader)
            && Replicas.ValueEquals(other.Replicas)
            && Isr.ValueEquals(other.Isr)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Partition);
        hash.AddValue(Leader);
        hash.AddValue(Replicas);
        hash.AddValue(Isr);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
