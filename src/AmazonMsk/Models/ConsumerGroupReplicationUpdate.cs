using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record ConsumerGroupReplicationUpdate
{
    /// <summary>
    /// List of regular expression patterns indicating the consumer groups that should not be replicated.
    /// </summary>
    [JsonPropertyName("ConsumerGroupsToExclude")]
    public required IReadOnlyList<string> ConsumerGroupsToExclude
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of regular expression patterns indicating the consumer groups to copy.
    /// </summary>
    [JsonPropertyName("ConsumerGroupsToReplicate")]
    public required IReadOnlyList<string> ConsumerGroupsToReplicate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Enables synchronization of consumer groups to target cluster.
    /// </summary>
    [JsonPropertyName("DetectAndCopyNewConsumerGroups")]
    public required bool DetectAndCopyNewConsumerGroups { get; init; }

    /// <summary>
    /// Enables synchronization of consumer group offsets to target cluster. The translated offsets will be written to topic __consumer_offsets.
    /// </summary>
    [JsonPropertyName("SynchroniseConsumerGroupOffsets")]
    public required bool SynchroniseConsumerGroupOffsets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConsumerGroupReplicationUpdate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConsumerGroupsToExclude.ValueEquals(other.ConsumerGroupsToExclude)
            && ConsumerGroupsToReplicate.ValueEquals(other.ConsumerGroupsToReplicate)
            && DetectAndCopyNewConsumerGroups.ValueEquals(other.DetectAndCopyNewConsumerGroups)
            && SynchroniseConsumerGroupOffsets.ValueEquals(other.SynchroniseConsumerGroupOffsets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConsumerGroupsToExclude);
        hash.AddValue(ConsumerGroupsToReplicate);
        hash.AddValue(DetectAndCopyNewConsumerGroups);
        hash.AddValue(SynchroniseConsumerGroupOffsets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
