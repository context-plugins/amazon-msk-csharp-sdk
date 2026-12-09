using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record Provisioned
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
    [JsonPropertyName("CurrentBrokerSoftwareInfo")]
    public BrokerSoftwareInfo? CurrentBrokerSoftwareInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientAuthentication")]
    public ClientAuthentication? ClientAuthentication { get; init; }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoggingInfo")]
    public LoggingInfo? LoggingInfo { get; init; }

    /// <summary>
    /// The number of broker nodes in the cluster.
    /// </summary>
    [JsonPropertyName("NumberOfBrokerNodes")]
    public required int NumberOfBrokerNodes { get; init; }

    /// <summary>
    /// The connection string to use to connect to the Apache ZooKeeper cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZookeeperConnectString")]
    public string? ZookeeperConnectString { get; init; }

    /// <summary>
    /// The connection string to use to connect to the Apache ZooKeeper cluster on a TLS port.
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
}
