using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record V1ConnectorsRequest
{
    [JsonPropertyName("capacity")]
    public required Capacity Capacity
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A map of keys to values that represent the configuration for the connector.
    /// </summary>
    [JsonPropertyName("connectorConfiguration")]
    public required IReadOnlyDictionary<string, string> ConnectorConfiguration
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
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
    [JsonPropertyName("connectorName")]
    public required string ConnectorName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("kafkaCluster")]
    public required KafkaconnectKafkaCluster KafkaCluster
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("kafkaClusterClientAuthentication")]
    public required KafkaconnectKafkaClusterClientAuthentication KafkaClusterClientAuthentication
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("kafkaClusterEncryptionInTransit")]
    public required KafkaconnectKafkaClusterEncryptionInTransit KafkaClusterEncryptionInTransit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of Kafka Connect. It has to be compatible with both the Apache Kafka cluster's version and the plugins.
    /// </summary>
    [JsonPropertyName("kafkaConnectVersion")]
    public required string KafkaConnectVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logDelivery")]
    public KafkaconnectLogDelivery? LogDelivery { get; init; }

    /// <summary>
    /// The network type of the connector. It gives connectors connectivity to either IPv4 (IPV4) or IPv4 and IPv6 (DUAL) destinations. Defaults to IPV4.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkType")]
    public string? NetworkType { get; init; }

    /// <summary>
    /// Amazon MSK Connect does not currently support specifying multiple plugins as a list. To use more than one plugin for your connector, you can create a single custom plugin using a ZIP file that bundles multiple plugins together. Specifies which plugin to use for the connector. You must specify a single-element list containing one customPlugin object.
    /// </summary>
    [JsonPropertyName("plugins")]
    public required IReadOnlyList<Plugin> Plugins
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role used by the connector to access the Amazon Web Services resources that it needs. The types of resources depends on the logic of the connector. For example, a connector that has Amazon S3 as a destination must have permissions that allow it to write to the S3 destination bucket.
    /// </summary>
    [JsonPropertyName("serviceExecutionRoleArn")]
    public required string ServiceExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workerConfiguration")]
    public WorkerConfiguration? WorkerConfiguration { get; init; }

    /// <summary>
    /// The tags you want to attach to the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1ConnectorsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Capacity.ValueEquals(other.Capacity)
            && ConnectorConfiguration.ValueEquals(other.ConnectorConfiguration)
            && ConnectorDescription.ValueEquals(other.ConnectorDescription)
            && ConnectorName.ValueEquals(other.ConnectorName)
            && KafkaCluster.ValueEquals(other.KafkaCluster)
            && KafkaClusterClientAuthentication.ValueEquals(other.KafkaClusterClientAuthentication)
            && KafkaClusterEncryptionInTransit.ValueEquals(other.KafkaClusterEncryptionInTransit)
            && KafkaConnectVersion.ValueEquals(other.KafkaConnectVersion)
            && LogDelivery.ValueEquals(other.LogDelivery)
            && NetworkType.ValueEquals(other.NetworkType)
            && Plugins.ValueEquals(other.Plugins)
            && ServiceExecutionRoleArn.ValueEquals(other.ServiceExecutionRoleArn)
            && WorkerConfiguration.ValueEquals(other.WorkerConfiguration)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Capacity);
        hash.AddValue(ConnectorConfiguration);
        hash.AddValue(ConnectorDescription);
        hash.AddValue(ConnectorName);
        hash.AddValue(KafkaCluster);
        hash.AddValue(KafkaClusterClientAuthentication);
        hash.AddValue(KafkaClusterEncryptionInTransit);
        hash.AddValue(KafkaConnectVersion);
        hash.AddValue(LogDelivery);
        hash.AddValue(NetworkType);
        hash.AddValue(Plugins);
        hash.AddValue(ServiceExecutionRoleArn);
        hash.AddValue(WorkerConfiguration);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
