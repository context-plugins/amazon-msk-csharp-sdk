using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record DescribeConnectorResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacity")]
    public CapacityDescription? Capacity { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorArn")]
    public string? ConnectorArn { get; init; }

    /// <summary>
    /// A map of keys to values that represent the configuration for the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorConfiguration")]
    public IReadOnlyDictionary<string, string>? ConnectorConfiguration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A summary description of the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorDescription")]
    public string? ConnectorDescription { get; init; }

    /// <summary>
    /// The name of the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorName")]
    public string? ConnectorName { get; init; }

    /// <summary>
    /// The state of the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorState")]
    public string? ConnectorState { get; init; }

    /// <summary>
    /// The time the connector was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The current version of the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentVersion")]
    public string? CurrentVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kafkaCluster")]
    public KafkaconnectKafkaClusterDescription? KafkaCluster { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kafkaClusterClientAuthentication")]
    public KafkaClusterClientAuthenticationDescription? KafkaClusterClientAuthentication { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kafkaClusterEncryptionInTransit")]
    public KafkaClusterEncryptionInTransitDescription? KafkaClusterEncryptionInTransit { get; init; }

    /// <summary>
    /// The version of Kafka Connect. It has to be compatible with both the Apache Kafka cluster's version and the plugins.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kafkaConnectVersion")]
    public string? KafkaConnectVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logDelivery")]
    public LogDeliveryDescription? LogDelivery { get; init; }

    /// <summary>
    /// The network type of the connector. It gives connectors connectivity to either IPv4 (IPV4) or IPv4 and IPv6 (DUAL) destinations. Defaults to IPV4.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkType")]
    public string? NetworkType { get; init; }

    /// <summary>
    /// Specifies which plugins were used for this connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("plugins")]
    public IReadOnlyList<PluginDescription>? Plugins { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role used by the connector to access Amazon Web Services resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceExecutionRoleArn")]
    public string? ServiceExecutionRoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workerConfiguration")]
    public WorkerConfigurationDescription? WorkerConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stateDescription")]
    public StateDescription? StateDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeConnectorResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Capacity.ValueEquals(other.Capacity)
            && ConnectorArn.ValueEquals(other.ConnectorArn)
            && ConnectorConfiguration.ValueEquals(other.ConnectorConfiguration)
            && ConnectorDescription.ValueEquals(other.ConnectorDescription)
            && ConnectorName.ValueEquals(other.ConnectorName)
            && ConnectorState.ValueEquals(other.ConnectorState)
            && CreationTime.ValueEquals(other.CreationTime)
            && CurrentVersion.ValueEquals(other.CurrentVersion)
            && KafkaCluster.ValueEquals(other.KafkaCluster)
            && KafkaClusterClientAuthentication.ValueEquals(other.KafkaClusterClientAuthentication)
            && KafkaClusterEncryptionInTransit.ValueEquals(other.KafkaClusterEncryptionInTransit)
            && KafkaConnectVersion.ValueEquals(other.KafkaConnectVersion)
            && LogDelivery.ValueEquals(other.LogDelivery)
            && NetworkType.ValueEquals(other.NetworkType)
            && Plugins.ValueEquals(other.Plugins)
            && ServiceExecutionRoleArn.ValueEquals(other.ServiceExecutionRoleArn)
            && WorkerConfiguration.ValueEquals(other.WorkerConfiguration)
            && StateDescription.ValueEquals(other.StateDescription)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Capacity);
        hash.AddValue(ConnectorArn);
        hash.AddValue(ConnectorConfiguration);
        hash.AddValue(ConnectorDescription);
        hash.AddValue(ConnectorName);
        hash.AddValue(ConnectorState);
        hash.AddValue(CreationTime);
        hash.AddValue(CurrentVersion);
        hash.AddValue(KafkaCluster);
        hash.AddValue(KafkaClusterClientAuthentication);
        hash.AddValue(KafkaClusterEncryptionInTransit);
        hash.AddValue(KafkaConnectVersion);
        hash.AddValue(LogDelivery);
        hash.AddValue(NetworkType);
        hash.AddValue(Plugins);
        hash.AddValue(ServiceExecutionRoleArn);
        hash.AddValue(WorkerConfiguration);
        hash.AddValue(StateDescription);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
