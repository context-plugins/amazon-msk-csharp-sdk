using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record ReplicatorSummary
{
    /// <summary>
    /// The time the replicator was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The current version of the replicator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentVersion")]
    public string? CurrentVersion { get; init; }

    /// <summary>
    /// Whether this resource is a replicator reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsReplicatorReference")]
    public bool? IsReplicatorReference { get; init; }

    /// <summary>
    /// Kafka Clusters used in setting up sources / targets for replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KafkaClustersSummary")]
    public IReadOnlyList<KafkaClusterSummary>? KafkaClustersSummary { get; init; }

    /// <summary>
    /// A list of summarized information of replications between clusters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationInfoSummaryList")]
    public IReadOnlyList<ReplicationInfoSummary>? ReplicationInfoSummaryList { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the replicator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicatorArn")]
    public string? ReplicatorArn { get; init; }

    /// <summary>
    /// The name of the replicator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicatorName")]
    public string? ReplicatorName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the replicator resource in the region where the replicator was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicatorResourceArn")]
    public string? ReplicatorResourceArn { get; init; }

    /// <summary>
    /// State of the replicator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicatorState")]
    public ReplicatorState? ReplicatorState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReplicatorSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CreationTime.ValueEquals(other.CreationTime)
            && CurrentVersion.ValueEquals(other.CurrentVersion)
            && IsReplicatorReference.ValueEquals(other.IsReplicatorReference)
            && KafkaClustersSummary.ValueEquals(other.KafkaClustersSummary)
            && ReplicationInfoSummaryList.ValueEquals(other.ReplicationInfoSummaryList)
            && ReplicatorArn.ValueEquals(other.ReplicatorArn)
            && ReplicatorName.ValueEquals(other.ReplicatorName)
            && ReplicatorResourceArn.ValueEquals(other.ReplicatorResourceArn)
            && ReplicatorState.ValueEquals(other.ReplicatorState)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CreationTime);
        hash.AddValue(CurrentVersion);
        hash.AddValue(IsReplicatorReference);
        hash.AddValue(KafkaClustersSummary);
        hash.AddValue(ReplicationInfoSummaryList);
        hash.AddValue(ReplicatorArn);
        hash.AddValue(ReplicatorName);
        hash.AddValue(ReplicatorResourceArn);
        hash.AddValue(ReplicatorState);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
