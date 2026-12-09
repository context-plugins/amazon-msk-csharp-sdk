using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record ReplicationV1ReplicatorsRequest
{
    /// <summary>
    /// A summary description of the replicator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Kafka Clusters to use in setting up sources / targets for replication.
    /// </summary>
    [JsonPropertyName("KafkaClusters")]
    public required IReadOnlyList<KafkaCluster> KafkaClusters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of replication configurations, where each configuration targets a given source cluster to target cluster replication flow.
    /// </summary>
    [JsonPropertyName("ReplicationInfoList")]
    public required IReadOnlyList<ReplicationInfo> ReplicationInfoList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the replicator. Alpha-numeric characters with '-' are allowed.
    /// </summary>
    [JsonPropertyName("ReplicatorName")]
    public required string ReplicatorName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the IAM role used by the replicator to access resources in the customer's account (e.g source and target clusters)
    /// </summary>
    [JsonPropertyName("ServiceExecutionRoleArn")]
    public required string ServiceExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of tags to attach to created Replicator.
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

    public virtual bool Equals(ReplicationV1ReplicatorsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && KafkaClusters.ValueEquals(other.KafkaClusters)
            && ReplicationInfoList.ValueEquals(other.ReplicationInfoList)
            && ReplicatorName.ValueEquals(other.ReplicatorName)
            && ServiceExecutionRoleArn.ValueEquals(other.ServiceExecutionRoleArn)
            && Tags.ValueEquals(other.Tags)
            && LogDelivery.ValueEquals(other.LogDelivery)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(KafkaClusters);
        hash.AddValue(ReplicationInfoList);
        hash.AddValue(ReplicatorName);
        hash.AddValue(ServiceExecutionRoleArn);
        hash.AddValue(Tags);
        hash.AddValue(LogDelivery);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
