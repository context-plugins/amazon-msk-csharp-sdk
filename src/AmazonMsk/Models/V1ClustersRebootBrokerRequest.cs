using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record V1ClustersRebootBrokerRequest
{
    /// <summary>
    /// The list of broker IDs to be rebooted. The reboot-broker operation supports rebooting one broker at a time.
    /// </summary>
    [JsonPropertyName("BrokerIds")]
    public required IReadOnlyList<string> BrokerIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1ClustersRebootBrokerRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BrokerIds.ValueEquals(other.BrokerIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BrokerIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
