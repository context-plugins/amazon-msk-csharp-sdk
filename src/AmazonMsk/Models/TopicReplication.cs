using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record TopicReplication
{
    /// <summary>
    /// Whether to periodically configure remote topic ACLs to match their corresponding upstream topics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CopyAccessControlListsForTopics")]
    public bool? CopyAccessControlListsForTopics { get; init; }

    /// <summary>
    /// Whether to periodically configure remote topics to match their corresponding upstream topics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CopyTopicConfigurations")]
    public bool? CopyTopicConfigurations { get; init; }

    /// <summary>
    /// Whether to periodically check for new topics and partitions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DetectAndCopyNewTopics")]
    public bool? DetectAndCopyNewTopics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartingPosition")]
    public ReplicationStartingPosition? StartingPosition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TopicNameConfiguration")]
    public ReplicationTopicNameConfiguration? TopicNameConfiguration { get; init; }

    /// <summary>
    /// List of regular expression patterns indicating the topics that should not be replicated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TopicsToExclude")]
    public IReadOnlyList<string>? TopicsToExclude { get; init; }

    /// <summary>
    /// List of regular expression patterns indicating the topics to copy.
    /// </summary>
    [JsonPropertyName("TopicsToReplicate")]
    public required IReadOnlyList<string> TopicsToReplicate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TopicReplication? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CopyAccessControlListsForTopics.ValueEquals(other.CopyAccessControlListsForTopics)
            && CopyTopicConfigurations.ValueEquals(other.CopyTopicConfigurations)
            && DetectAndCopyNewTopics.ValueEquals(other.DetectAndCopyNewTopics)
            && StartingPosition.ValueEquals(other.StartingPosition)
            && TopicNameConfiguration.ValueEquals(other.TopicNameConfiguration)
            && TopicsToExclude.ValueEquals(other.TopicsToExclude)
            && TopicsToReplicate.ValueEquals(other.TopicsToReplicate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CopyAccessControlListsForTopics);
        hash.AddValue(CopyTopicConfigurations);
        hash.AddValue(DetectAndCopyNewTopics);
        hash.AddValue(StartingPosition);
        hash.AddValue(TopicNameConfiguration);
        hash.AddValue(TopicsToExclude);
        hash.AddValue(TopicsToReplicate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
