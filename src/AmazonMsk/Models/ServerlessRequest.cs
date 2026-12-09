using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record ServerlessRequest
{
    /// <summary>
    /// The configuration of the Amazon VPCs for the cluster.
    /// </summary>
    [JsonPropertyName("VpcConfigs")]
    public required IReadOnlyList<VpcConfig> VpcConfigs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientAuthentication")]
    public ServerlessClientAuthentication? ClientAuthentication { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServerlessRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcConfigs.ValueEquals(other.VpcConfigs)
            && ClientAuthentication.ValueEquals(other.ClientAuthentication)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcConfigs);
        hash.AddValue(ClientAuthentication);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
