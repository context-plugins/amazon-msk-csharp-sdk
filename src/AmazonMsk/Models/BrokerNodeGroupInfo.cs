using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record BrokerNodeGroupInfo
{
    /// <summary>
    /// The distribution of broker nodes across Availability Zones. This is an optional parameter. If you don't specify it, Amazon MSK gives it the value DEFAULT. You can also explicitly set this parameter to the value DEFAULT. No other values are currently allowed. Amazon MSK distributes the broker nodes evenly across the Availability Zones that correspond to the subnets you provide when you create the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BrokerAZDistribution")]
    public BrokerAzDistribution? BrokerAzDistribution { get; init; }

    /// <summary>
    /// The list of subnets to connect to in the client virtual private cloud (VPC). AWS creates elastic network interfaces inside these subnets. Client applications use elastic network interfaces to produce and consume data. Client subnets can't occupy the Availability Zone with ID use use1-az3.
    /// </summary>
    [JsonPropertyName("ClientSubnets")]
    public required IReadOnlyList<string> ClientSubnets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of Amazon EC2 instances to use for Apache Kafka brokers. The following instance types are allowed: kafka.m5.large, kafka.m5.xlarge, kafka.m5.2xlarge, kafka.m5.4xlarge, kafka.m5.12xlarge, and kafka.m5.24xlarge.
    /// </summary>
    [JsonPropertyName("InstanceType")]
    public required string InstanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The AWS security groups to associate with the elastic network interfaces in order to specify who can connect to and communicate with the Amazon MSK cluster. If you don't specify a security group, Amazon MSK uses the default security group associated with the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroups")]
    public IReadOnlyList<string>? SecurityGroups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageInfo")]
    public StorageInfo? StorageInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectivityInfo")]
    public ConnectivityInfo? ConnectivityInfo { get; init; }

    /// <summary>
    /// The list of zoneIds for the cluster in the virtual private cloud (VPC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZoneIds")]
    public IReadOnlyList<string>? ZoneIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BrokerNodeGroupInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BrokerAzDistribution.ValueEquals(other.BrokerAzDistribution)
            && ClientSubnets.ValueEquals(other.ClientSubnets)
            && InstanceType.ValueEquals(other.InstanceType)
            && SecurityGroups.ValueEquals(other.SecurityGroups)
            && StorageInfo.ValueEquals(other.StorageInfo)
            && ConnectivityInfo.ValueEquals(other.ConnectivityInfo)
            && ZoneIds.ValueEquals(other.ZoneIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BrokerAzDistribution);
        hash.AddValue(ClientSubnets);
        hash.AddValue(InstanceType);
        hash.AddValue(SecurityGroups);
        hash.AddValue(StorageInfo);
        hash.AddValue(ConnectivityInfo);
        hash.AddValue(ZoneIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
