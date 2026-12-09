using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record V1ClustersNodesStorageRequest
{
    /// <summary>
    /// The version of cluster to update from. A successful operation will then generate a new version.
    /// </summary>
    [JsonPropertyName("CurrentVersion")]
    public required string CurrentVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Describes the target volume size and the ID of the broker to apply the update to.
    /// </summary>
    [JsonPropertyName("TargetBrokerEBSVolumeInfo")]
    public required IReadOnlyList<BrokerEbsVolumeInfo> TargetBrokerEbsVolumeInfo
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1ClustersNodesStorageRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CurrentVersion.ValueEquals(other.CurrentVersion)
            && TargetBrokerEbsVolumeInfo.ValueEquals(other.TargetBrokerEbsVolumeInfo)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CurrentVersion);
        hash.AddValue(TargetBrokerEbsVolumeInfo);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
