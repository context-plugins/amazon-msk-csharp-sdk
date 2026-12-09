using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record V1VpcConnectionRequest
{
    /// <summary>
    /// The cluster Amazon Resource Name (ARN) for the VPC connection.
    /// </summary>
    [JsonPropertyName("TargetClusterArn")]
    public required string TargetClusterArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The authentication type of VPC connection.
    /// </summary>
    [JsonPropertyName("Authentication")]
    public required string Authentication
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The VPC ID of VPC connection.
    /// </summary>
    [JsonPropertyName("VpcId")]
    public required string VpcId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of client subnets.
    /// </summary>
    [JsonPropertyName("ClientSubnets")]
    public required IReadOnlyList<string> ClientSubnets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of security groups.
    /// </summary>
    [JsonPropertyName("SecurityGroups")]
    public required IReadOnlyList<string> SecurityGroups
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    public virtual bool Equals(V1VpcConnectionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TargetClusterArn.ValueEquals(other.TargetClusterArn)
            && Authentication.ValueEquals(other.Authentication)
            && VpcId.ValueEquals(other.VpcId)
            && ClientSubnets.ValueEquals(other.ClientSubnets)
            && SecurityGroups.ValueEquals(other.SecurityGroups)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TargetClusterArn);
        hash.AddValue(Authentication);
        hash.AddValue(VpcId);
        hash.AddValue(ClientSubnets);
        hash.AddValue(SecurityGroups);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
