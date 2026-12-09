using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record ZookeeperNodeInfo
{
    /// <summary>
    /// The attached elastic network interface of the broker.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachedENIId")]
    public string? AttachedEniId { get; init; }

    /// <summary>
    /// The virtual private cloud (VPC) IP address of the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientVpcIpAddress")]
    public string? ClientVpcIpAddress { get; init; }

    /// <summary>
    /// Endpoints for accessing the ZooKeeper.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Endpoints")]
    public IReadOnlyList<string>? Endpoints { get; init; }

    /// <summary>
    /// The role-specific ID for Zookeeper.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZookeeperId")]
    public double? ZookeeperId { get; init; }

    /// <summary>
    /// The version of Zookeeper.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZookeeperVersion")]
    public string? ZookeeperVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ZookeeperNodeInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AttachedEniId.ValueEquals(other.AttachedEniId)
            && ClientVpcIpAddress.ValueEquals(other.ClientVpcIpAddress)
            && Endpoints.ValueEquals(other.Endpoints)
            && ZookeeperId.ValueEquals(other.ZookeeperId)
            && ZookeeperVersion.ValueEquals(other.ZookeeperVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AttachedEniId);
        hash.AddValue(ClientVpcIpAddress);
        hash.AddValue(Endpoints);
        hash.AddValue(ZookeeperId);
        hash.AddValue(ZookeeperVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
