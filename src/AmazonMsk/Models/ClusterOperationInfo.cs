using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record ClusterOperationInfo
{
    /// <summary>
    /// The ID of the API request that triggered this operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientRequestId")]
    public string? ClientRequestId { get; init; }

    /// <summary>
    /// ARN of the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterArn")]
    public string? ClusterArn { get; init; }

    /// <summary>
    /// The time that the operation was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The time at which the operation finished.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorInfo")]
    public ErrorInfo? ErrorInfo { get; init; }

    /// <summary>
    /// ARN of the cluster operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationArn")]
    public string? OperationArn { get; init; }

    /// <summary>
    /// State of the cluster operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationState")]
    public string? OperationState { get; init; }

    /// <summary>
    /// Steps completed during the operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationSteps")]
    public IReadOnlyList<ClusterOperationStep>? OperationSteps { get; init; }

    /// <summary>
    /// Type of the cluster operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationType")]
    public string? OperationType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceClusterInfo")]
    public MutableClusterInfo? SourceClusterInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetClusterInfo")]
    public MutableClusterInfo? TargetClusterInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConnectionInfo")]
    public VpcConnectionInfo? VpcConnectionInfo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClusterOperationInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientRequestId.ValueEquals(other.ClientRequestId)
            && ClusterArn.ValueEquals(other.ClusterArn)
            && CreationTime.ValueEquals(other.CreationTime)
            && EndTime.ValueEquals(other.EndTime)
            && ErrorInfo.ValueEquals(other.ErrorInfo)
            && OperationArn.ValueEquals(other.OperationArn)
            && OperationState.ValueEquals(other.OperationState)
            && OperationSteps.ValueEquals(other.OperationSteps)
            && OperationType.ValueEquals(other.OperationType)
            && SourceClusterInfo.ValueEquals(other.SourceClusterInfo)
            && TargetClusterInfo.ValueEquals(other.TargetClusterInfo)
            && VpcConnectionInfo.ValueEquals(other.VpcConnectionInfo)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientRequestId);
        hash.AddValue(ClusterArn);
        hash.AddValue(CreationTime);
        hash.AddValue(EndTime);
        hash.AddValue(ErrorInfo);
        hash.AddValue(OperationArn);
        hash.AddValue(OperationState);
        hash.AddValue(OperationSteps);
        hash.AddValue(OperationType);
        hash.AddValue(SourceClusterInfo);
        hash.AddValue(TargetClusterInfo);
        hash.AddValue(VpcConnectionInfo);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
