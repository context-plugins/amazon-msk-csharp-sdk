using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record V1ClustersRequest
{
    [JsonPropertyName("BrokerNodeGroupInfo")]
    public required BrokerNodeGroupInfo BrokerNodeGroupInfo
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rebalancing")]
    public Rebalancing? Rebalancing { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientAuthentication")]
    public ClientAuthentication? ClientAuthentication { get; init; }

    /// <summary>
    /// The name of the cluster.
    /// </summary>
    [JsonPropertyName("ClusterName")]
    public required string ClusterName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigurationInfo")]
    public ConfigurationInfo? ConfigurationInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionInfo")]
    public EncryptionInfo? EncryptionInfo { get; init; }

    /// <summary>
    /// Specifies the level of monitoring for the MSK cluster. The possible values are DEFAULT, PER_BROKER, PER_TOPIC_PER_BROKER, and PER_TOPIC_PER_PARTITION.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnhancedMonitoring")]
    public EnhancedMonitoring? EnhancedMonitoring { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpenMonitoring")]
    public OpenMonitoringInfo? OpenMonitoring { get; init; }

    /// <summary>
    /// The version of Apache Kafka.
    /// </summary>
    [JsonPropertyName("KafkaVersion")]
    public required string KafkaVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoggingInfo")]
    public LoggingInfo? LoggingInfo { get; init; }

    /// <summary>
    /// The number of broker nodes in the cluster.
    /// </summary>
    [JsonPropertyName("NumberOfBrokerNodes")]
    public required int NumberOfBrokerNodes { get; init; }

    /// <summary>
    /// Create tags when creating the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// This controls storage mode for supported storage tiers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageMode")]
    public StorageMode? StorageMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1ClustersRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BrokerNodeGroupInfo.ValueEquals(other.BrokerNodeGroupInfo)
            && Rebalancing.ValueEquals(other.Rebalancing)
            && ClientAuthentication.ValueEquals(other.ClientAuthentication)
            && ClusterName.ValueEquals(other.ClusterName)
            && ConfigurationInfo.ValueEquals(other.ConfigurationInfo)
            && EncryptionInfo.ValueEquals(other.EncryptionInfo)
            && EnhancedMonitoring.ValueEquals(other.EnhancedMonitoring)
            && OpenMonitoring.ValueEquals(other.OpenMonitoring)
            && KafkaVersion.ValueEquals(other.KafkaVersion)
            && LoggingInfo.ValueEquals(other.LoggingInfo)
            && NumberOfBrokerNodes.ValueEquals(other.NumberOfBrokerNodes)
            && Tags.ValueEquals(other.Tags)
            && StorageMode.ValueEquals(other.StorageMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BrokerNodeGroupInfo);
        hash.AddValue(Rebalancing);
        hash.AddValue(ClientAuthentication);
        hash.AddValue(ClusterName);
        hash.AddValue(ConfigurationInfo);
        hash.AddValue(EncryptionInfo);
        hash.AddValue(EnhancedMonitoring);
        hash.AddValue(OpenMonitoring);
        hash.AddValue(KafkaVersion);
        hash.AddValue(LoggingInfo);
        hash.AddValue(NumberOfBrokerNodes);
        hash.AddValue(Tags);
        hash.AddValue(StorageMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
