using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record BrokerCountUpdateInfo
{
    /// <summary>
    /// Kafka Broker IDs of brokers being created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedBrokerIds")]
    public IReadOnlyList<double>? CreatedBrokerIds { get; init; }

    /// <summary>
    /// Kafka Broker IDs of brokers being deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletedBrokerIds")]
    public IReadOnlyList<double>? DeletedBrokerIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BrokerCountUpdateInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CreatedBrokerIds.ValueEquals(other.CreatedBrokerIds)
            && DeletedBrokerIds.ValueEquals(other.DeletedBrokerIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CreatedBrokerIds);
        hash.AddValue(DeletedBrokerIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
