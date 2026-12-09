using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record Cluster
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies a cluster operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveOperationArn")]
    public string? ActiveOperationArn { get; init; }

    /// <summary>
    /// Cluster Type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterType")]
    public ClusterType? ClusterType { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterArn")]
    public string? ClusterArn { get; init; }

    /// <summary>
    /// The name of the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterName")]
    public string? ClusterName { get; init; }

    /// <summary>
    /// The time when the cluster was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The current version of the MSK cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentVersion")]
    public string? CurrentVersion { get; init; }

    /// <summary>
    /// The state of the cluster. The possible states are ACTIVE, CREATING, DELETING, FAILED, HEALING, MAINTENANCE, REBOOTING_BROKER, and UPDATING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public State? State { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateInfo")]
    public StateInfo? StateInfo { get; init; }

    /// <summary>
    /// Tags attached to the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Provisioned")]
    public Provisioned? Provisioned { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Serverless")]
    public Serverless? Serverless { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Cluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActiveOperationArn.ValueEquals(other.ActiveOperationArn)
            && ClusterType.ValueEquals(other.ClusterType)
            && ClusterArn.ValueEquals(other.ClusterArn)
            && ClusterName.ValueEquals(other.ClusterName)
            && CreationTime.ValueEquals(other.CreationTime)
            && CurrentVersion.ValueEquals(other.CurrentVersion)
            && State.ValueEquals(other.State)
            && StateInfo.ValueEquals(other.StateInfo)
            && Tags.ValueEquals(other.Tags)
            && Provisioned.ValueEquals(other.Provisioned)
            && Serverless.ValueEquals(other.Serverless)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActiveOperationArn);
        hash.AddValue(ClusterType);
        hash.AddValue(ClusterArn);
        hash.AddValue(ClusterName);
        hash.AddValue(CreationTime);
        hash.AddValue(CurrentVersion);
        hash.AddValue(State);
        hash.AddValue(StateInfo);
        hash.AddValue(Tags);
        hash.AddValue(Provisioned);
        hash.AddValue(Serverless);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
