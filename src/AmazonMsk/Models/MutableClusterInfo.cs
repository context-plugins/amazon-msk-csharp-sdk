using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record MutableClusterInfo
{
    /// <summary>
    /// Specifies the size of the EBS volume and the ID of the associated broker.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BrokerEBSVolumeInfo")]
    public IReadOnlyList<BrokerEbsVolumeInfo>? BrokerEbsVolumeInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigurationInfo")]
    public ConfigurationInfo? ConfigurationInfo { get; init; }

    /// <summary>
    /// The number of broker nodes in the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfBrokerNodes")]
    public int? NumberOfBrokerNodes { get; init; }

    /// <summary>
    /// Specifies which Apache Kafka metrics Amazon MSK gathers and sends to Amazon CloudWatch for this cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnhancedMonitoring")]
    public EnhancedMonitoringVariantAtmdpx? EnhancedMonitoring { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpenMonitoring")]
    public OpenMonitoring? OpenMonitoring { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZookeeperAccess")]
    public ZookeeperAccess? ZookeeperAccess { get; init; }

    /// <summary>
    /// The Apache Kafka version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KafkaVersion")]
    public string? KafkaVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoggingInfo")]
    public LoggingInfo? LoggingInfo { get; init; }

    /// <summary>
    /// Information about the Amazon MSK broker type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public string? InstanceType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientAuthentication")]
    public ClientAuthentication? ClientAuthentication { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionInfo")]
    public EncryptionInfo? EncryptionInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectivityInfo")]
    public ConnectivityInfo? ConnectivityInfo { get; init; }

    /// <summary>
    /// This controls storage mode for supported storage tiers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageMode")]
    public StorageMode? StorageMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BrokerCountUpdateInfo")]
    public BrokerCountUpdateInfo? BrokerCountUpdateInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rebalancing")]
    public Rebalancing? Rebalancing { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MutableClusterInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BrokerEbsVolumeInfo.ValueEquals(other.BrokerEbsVolumeInfo)
            && ConfigurationInfo.ValueEquals(other.ConfigurationInfo)
            && NumberOfBrokerNodes.ValueEquals(other.NumberOfBrokerNodes)
            && EnhancedMonitoring.ValueEquals(other.EnhancedMonitoring)
            && OpenMonitoring.ValueEquals(other.OpenMonitoring)
            && ZookeeperAccess.ValueEquals(other.ZookeeperAccess)
            && KafkaVersion.ValueEquals(other.KafkaVersion)
            && LoggingInfo.ValueEquals(other.LoggingInfo)
            && InstanceType.ValueEquals(other.InstanceType)
            && ClientAuthentication.ValueEquals(other.ClientAuthentication)
            && EncryptionInfo.ValueEquals(other.EncryptionInfo)
            && ConnectivityInfo.ValueEquals(other.ConnectivityInfo)
            && StorageMode.ValueEquals(other.StorageMode)
            && BrokerCountUpdateInfo.ValueEquals(other.BrokerCountUpdateInfo)
            && Rebalancing.ValueEquals(other.Rebalancing)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BrokerEbsVolumeInfo);
        hash.AddValue(ConfigurationInfo);
        hash.AddValue(NumberOfBrokerNodes);
        hash.AddValue(EnhancedMonitoring);
        hash.AddValue(OpenMonitoring);
        hash.AddValue(ZookeeperAccess);
        hash.AddValue(KafkaVersion);
        hash.AddValue(LoggingInfo);
        hash.AddValue(InstanceType);
        hash.AddValue(ClientAuthentication);
        hash.AddValue(EncryptionInfo);
        hash.AddValue(ConnectivityInfo);
        hash.AddValue(StorageMode);
        hash.AddValue(BrokerCountUpdateInfo);
        hash.AddValue(Rebalancing);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
