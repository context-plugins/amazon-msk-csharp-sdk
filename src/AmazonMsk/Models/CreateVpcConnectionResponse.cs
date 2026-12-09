using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record CreateVpcConnectionResponse
{
    /// <summary>
    /// The VPC connection ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConnectionArn")]
    public string? VpcConnectionArn { get; init; }

    /// <summary>
    /// The State of Vpc Connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateManagedStreamingForKafkaVpcConnectionApi? State { get; init; }

    /// <summary>
    /// The authentication type of VPC connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Authentication")]
    public string? Authentication { get; init; }

    /// <summary>
    /// The VPC ID of the VPC connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The list of client subnets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientSubnets")]
    public IReadOnlyList<string>? ClientSubnets { get; init; }

    /// <summary>
    /// The list of security groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroups")]
    public IReadOnlyList<string>? SecurityGroups { get; init; }

    /// <summary>
    /// The creation time of VPC connection.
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

    public virtual bool Equals(CreateVpcConnectionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcConnectionArn.ValueEquals(other.VpcConnectionArn)
            && State.ValueEquals(other.State)
            && Authentication.ValueEquals(other.Authentication)
            && VpcId.ValueEquals(other.VpcId)
            && ClientSubnets.ValueEquals(other.ClientSubnets)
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
        hash.AddValue(State);
        hash.AddValue(Authentication);
        hash.AddValue(VpcId);
        hash.AddValue(ClientSubnets);
        hash.AddValue(SecurityGroups);
        hash.AddValue(CreationTime);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
