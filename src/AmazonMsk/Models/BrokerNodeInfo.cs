using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record BrokerNodeInfo
{
    /// <summary>
    /// The attached elastic network interface of the broker.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachedENIId")]
    public string? AttachedEniId { get; init; }

    /// <summary>
    /// The ID of the broker.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BrokerId")]
    public double? BrokerId { get; init; }

    /// <summary>
    /// The client subnet to which this broker node belongs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientSubnet")]
    public string? ClientSubnet { get; init; }

    /// <summary>
    /// The virtual private cloud (VPC) of the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientVpcIpAddress")]
    public string? ClientVpcIpAddress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentBrokerSoftwareInfo")]
    public BrokerSoftwareInfo? CurrentBrokerSoftwareInfo { get; init; }

    /// <summary>
    /// Endpoints for accessing the broker.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Endpoints")]
    public IReadOnlyList<string>? Endpoints { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BrokerNodeInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AttachedEniId.ValueEquals(other.AttachedEniId)
            && BrokerId.ValueEquals(other.BrokerId)
            && ClientSubnet.ValueEquals(other.ClientSubnet)
            && ClientVpcIpAddress.ValueEquals(other.ClientVpcIpAddress)
            && CurrentBrokerSoftwareInfo.ValueEquals(other.CurrentBrokerSoftwareInfo)
            && Endpoints.ValueEquals(other.Endpoints)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AttachedEniId);
        hash.AddValue(BrokerId);
        hash.AddValue(ClientSubnet);
        hash.AddValue(ClientVpcIpAddress);
        hash.AddValue(CurrentBrokerSoftwareInfo);
        hash.AddValue(Endpoints);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
