using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record ClusterInfo
{
    /// <summary>
    /// Arn of active cluster operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveOperationArn")]
    public string? ActiveOperationArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BrokerNodeGroupInfo")]
    public BrokerNodeGroupInfo? BrokerNodeGroupInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rebalancing")]
    public Rebalancing? Rebalancing { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientAuthentication")]
    public ClientAuthentication? ClientAuthentication { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterArn")]
    public string? ClusterArn { get; init; }

    /// <summary>
    /// The name of the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterName")]
    public string? ClusterName { get; init; }

    /// <summary>
    /// The time when the cluster was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentBrokerSoftwareInfo")]
    public BrokerSoftwareInfo? CurrentBrokerSoftwareInfo { get; init; }

    /// <summary>
    /// The current version of the MSK cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentVersion")]
    public string? CurrentVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionInfo")]
    public EncryptionInfo? EncryptionInfo { get; init; }

    /// <summary>
    /// Specifies which metrics are gathered for the MSK cluster. This property has the following possible values: DEFAULT, PER_BROKER, PER_TOPIC_PER_BROKER, and PER_TOPIC_PER_PARTITION. For a list of the metrics associated with each of these levels of monitoring, see Monitoring.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnhancedMonitoring")]
    public EnhancedMonitoringClusterInfo? EnhancedMonitoring { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpenMonitoring")]
    public OpenMonitoring? OpenMonitoring { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoggingInfo")]
    public LoggingInfo? LoggingInfo { get; init; }

    /// <summary>
    /// The number of broker nodes in the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfBrokerNodes")]
    public int? NumberOfBrokerNodes { get; init; }

    /// <summary>
    /// The state of the cluster. The possible states are ACTIVE, CREATING, DELETING, FAILED, HEALING, MAINTENANCE, REBOOTING_BROKER, and UPDATING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public State? State { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateInfo")]
    public StateInfo? StateInfo { get; init; }

    /// <summary>
    /// Tags attached to the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The connection string to use to connect to the Apache ZooKeeper cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZookeeperConnectString")]
    public string? ZookeeperConnectString { get; init; }

    /// <summary>
    /// The connection string to use to connect to zookeeper cluster on Tls port.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZookeeperConnectStringTls")]
    public string? ZookeeperConnectStringTls { get; init; }

    /// <summary>
    /// This controls storage mode for supported storage tiers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageMode")]
    public StorageMode? StorageMode { get; init; }

    /// <summary>
    /// Determines if there is an action required from the customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerActionStatus")]
    public CustomerActionStatus? CustomerActionStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClusterInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActiveOperationArn.ValueEquals(other.ActiveOperationArn)
            && BrokerNodeGroupInfo.ValueEquals(other.BrokerNodeGroupInfo)
            && Rebalancing.ValueEquals(other.Rebalancing)
            && ClientAuthentication.ValueEquals(other.ClientAuthentication)
            && ClusterArn.ValueEquals(other.ClusterArn)
            && ClusterName.ValueEquals(other.ClusterName)
            && CreationTime.ValueEquals(other.CreationTime)
            && CurrentBrokerSoftwareInfo.ValueEquals(other.CurrentBrokerSoftwareInfo)
            && CurrentVersion.ValueEquals(other.CurrentVersion)
            && EncryptionInfo.ValueEquals(other.EncryptionInfo)
            && EnhancedMonitoring.ValueEquals(other.EnhancedMonitoring)
            && OpenMonitoring.ValueEquals(other.OpenMonitoring)
            && LoggingInfo.ValueEquals(other.LoggingInfo)
            && NumberOfBrokerNodes.ValueEquals(other.NumberOfBrokerNodes)
            && State.ValueEquals(other.State)
            && StateInfo.ValueEquals(other.StateInfo)
            && Tags.ValueEquals(other.Tags)
            && ZookeeperConnectString.ValueEquals(other.ZookeeperConnectString)
            && ZookeeperConnectStringTls.ValueEquals(other.ZookeeperConnectStringTls)
            && StorageMode.ValueEquals(other.StorageMode)
            && CustomerActionStatus.ValueEquals(other.CustomerActionStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActiveOperationArn);
        hash.AddValue(BrokerNodeGroupInfo);
        hash.AddValue(Rebalancing);
        hash.AddValue(ClientAuthentication);
        hash.AddValue(ClusterArn);
        hash.AddValue(ClusterName);
        hash.AddValue(CreationTime);
        hash.AddValue(CurrentBrokerSoftwareInfo);
        hash.AddValue(CurrentVersion);
        hash.AddValue(EncryptionInfo);
        hash.AddValue(EnhancedMonitoring);
        hash.AddValue(OpenMonitoring);
        hash.AddValue(LoggingInfo);
        hash.AddValue(NumberOfBrokerNodes);
        hash.AddValue(State);
        hash.AddValue(StateInfo);
        hash.AddValue(Tags);
        hash.AddValue(ZookeeperConnectString);
        hash.AddValue(ZookeeperConnectStringTls);
        hash.AddValue(StorageMode);
        hash.AddValue(CustomerActionStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
