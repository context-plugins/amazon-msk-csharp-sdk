using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record DescribeReplicatorResponse
{
    /// <summary>
    /// The time when the replicator was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The current version number of the replicator.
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
    [JsonPropertyName("KafkaClusters")]
    public IReadOnlyList<KafkaClusterDescription>? KafkaClusters { get; init; }

    /// <summary>
    /// A list of replication configurations, where each configuration targets a given source cluster to target cluster replication flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationInfoList")]
    public IReadOnlyList<ReplicationInfoDescription>? ReplicationInfoList { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the replicator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicatorArn")]
    public string? ReplicatorArn { get; init; }

    /// <summary>
    /// The description of the replicator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicatorDescription")]
    public string? ReplicatorDescription { get; init; }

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

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role used by the replicator to access resources in the customer's account (e.g source and target clusters)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceExecutionRoleArn")]
    public string? ServiceExecutionRoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateInfo")]
    public ReplicationStateInfo? StateInfo { get; init; }

    /// <summary>
    /// List of tags attached to the Replicator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogDelivery")]
    public LogDelivery? LogDelivery { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeReplicatorResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CreationTime.ValueEquals(other.CreationTime)
            && CurrentVersion.ValueEquals(other.CurrentVersion)
            && IsReplicatorReference.ValueEquals(other.IsReplicatorReference)
            && KafkaClusters.ValueEquals(other.KafkaClusters)
            && ReplicationInfoList.ValueEquals(other.ReplicationInfoList)
            && ReplicatorArn.ValueEquals(other.ReplicatorArn)
            && ReplicatorDescription.ValueEquals(other.ReplicatorDescription)
            && ReplicatorName.ValueEquals(other.ReplicatorName)
            && ReplicatorResourceArn.ValueEquals(other.ReplicatorResourceArn)
            && ReplicatorState.ValueEquals(other.ReplicatorState)
            && ServiceExecutionRoleArn.ValueEquals(other.ServiceExecutionRoleArn)
            && StateInfo.ValueEquals(other.StateInfo)
            && Tags.ValueEquals(other.Tags)
            && LogDelivery.ValueEquals(other.LogDelivery)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CreationTime);
        hash.AddValue(CurrentVersion);
        hash.AddValue(IsReplicatorReference);
        hash.AddValue(KafkaClusters);
        hash.AddValue(ReplicationInfoList);
        hash.AddValue(ReplicatorArn);
        hash.AddValue(ReplicatorDescription);
        hash.AddValue(ReplicatorName);
        hash.AddValue(ReplicatorResourceArn);
        hash.AddValue(ReplicatorState);
        hash.AddValue(ServiceExecutionRoleArn);
        hash.AddValue(StateInfo);
        hash.AddValue(Tags);
        hash.AddValue(LogDelivery);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
