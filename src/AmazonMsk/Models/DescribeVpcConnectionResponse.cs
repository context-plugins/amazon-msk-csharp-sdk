using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record DescribeVpcConnectionResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies a MSK VPC connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConnectionArn")]
    public string? VpcConnectionArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies an MSK cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetClusterArn")]
    public string? TargetClusterArn { get; init; }

    /// <summary>
    /// The state of VPC connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateDescribeVpcConnectionResponse? State { get; init; }

    /// <summary>
    /// The authentication type of VPC connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Authentication")]
    public string? Authentication { get; init; }

    /// <summary>
    /// The VPC Id for the VPC connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The list of subnets for the VPC connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subnets")]
    public IReadOnlyList<string>? Subnets { get; init; }

    /// <summary>
    /// The list of security groups for the VPC connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroups")]
    public IReadOnlyList<string>? SecurityGroups { get; init; }

    /// <summary>
    /// The creation time of the VPC connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// A map of tags for the VPC connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeVpcConnectionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcConnectionArn.ValueEquals(other.VpcConnectionArn)
            && TargetClusterArn.ValueEquals(other.TargetClusterArn)
            && State.ValueEquals(other.State)
            && Authentication.ValueEquals(other.Authentication)
            && VpcId.ValueEquals(other.VpcId)
            && Subnets.ValueEquals(other.Subnets)
            && SecurityGroups.ValueEquals(other.SecurityGroups)
            && CreationTime.ValueEquals(other.CreationTime)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcConnectionArn);
        hash.AddValue(TargetClusterArn);
        hash.AddValue(State);
        hash.AddValue(Authentication);
        hash.AddValue(VpcId);
        hash.AddValue(Subnets);
        hash.AddValue(SecurityGroups);
        hash.AddValue(CreationTime);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
