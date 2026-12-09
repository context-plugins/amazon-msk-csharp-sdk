using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record ConsumerGroupReplication
{
    /// <summary>
    /// List of regular expression patterns indicating the consumer groups that should not be replicated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConsumerGroupsToExclude")]
    public IReadOnlyList<string>? ConsumerGroupsToExclude { get; init; }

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
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DetectAndCopyNewConsumerGroups")]
    public bool? DetectAndCopyNewConsumerGroups { get; init; }

    /// <summary>
    /// Enables synchronization of consumer group offsets to target cluster. The translated offsets will be written to topic __consumer_offsets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SynchroniseConsumerGroupOffsets")]
    public bool? SynchroniseConsumerGroupOffsets { get; init; }

    /// <summary>
    /// The consumer group offset synchronization mode. With LEGACY, offsets are synchronized when producers write to the source cluster. With ENHANCED, consumer offsets are synchronized regardless of producer location. ENHANCED requires a corresponding replicator that replicates data from the target cluster to the source cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConsumerGroupOffsetSyncMode")]
    public ConsumerGroupOffsetSyncMode? ConsumerGroupOffsetSyncMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConsumerGroupReplication? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConsumerGroupsToExclude.ValueEquals(other.ConsumerGroupsToExclude)
            && ConsumerGroupsToReplicate.ValueEquals(other.ConsumerGroupsToReplicate)
            && DetectAndCopyNewConsumerGroups.ValueEquals(other.DetectAndCopyNewConsumerGroups)
            && SynchroniseConsumerGroupOffsets.ValueEquals(other.SynchroniseConsumerGroupOffsets)
            && ConsumerGroupOffsetSyncMode.ValueEquals(other.ConsumerGroupOffsetSyncMode)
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
        hash.AddValue(ConsumerGroupOffsetSyncMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
