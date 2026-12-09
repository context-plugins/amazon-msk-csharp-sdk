using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record ClusterOperationV2Provisioned
{
    /// <summary>
    /// Steps completed during the operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationSteps")]
    public IReadOnlyList<ClusterOperationStep>? OperationSteps { get; init; }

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

    public virtual bool Equals(ClusterOperationV2Provisioned? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OperationSteps.ValueEquals(other.OperationSteps)
            && SourceClusterInfo.ValueEquals(other.SourceClusterInfo)
            && TargetClusterInfo.ValueEquals(other.TargetClusterInfo)
            && VpcConnectionInfo.ValueEquals(other.VpcConnectionInfo)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OperationSteps);
        hash.AddValue(SourceClusterInfo);
        hash.AddValue(TargetClusterInfo);
        hash.AddValue(VpcConnectionInfo);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
