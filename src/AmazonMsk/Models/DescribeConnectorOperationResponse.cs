using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record DescribeConnectorOperationResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorArn")]
    public string? ConnectorArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the connector operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorOperationArn")]
    public string? ConnectorOperationArn { get; init; }

    /// <summary>
    /// The state of the connector operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorOperationState")]
    public string? ConnectorOperationState { get; init; }

    /// <summary>
    /// The type of connector operation performed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorOperationType")]
    public string? ConnectorOperationType { get; init; }

    /// <summary>
    /// The array of operation steps taken.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operationSteps")]
    public IReadOnlyList<ConnectorOperationStep>? OperationSteps { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("originWorkerSetting")]
    public WorkerSetting? OriginWorkerSetting { get; init; }

    /// <summary>
    /// The origin connector configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("originConnectorConfiguration")]
    public IReadOnlyDictionary<string, string>? OriginConnectorConfiguration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetWorkerSetting")]
    public WorkerSetting? TargetWorkerSetting { get; init; }

    /// <summary>
    /// The target connector configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetConnectorConfiguration")]
    public IReadOnlyDictionary<string, string>? TargetConnectorConfiguration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorInfo")]
    public StateDescription? ErrorInfo { get; init; }

    /// <summary>
    /// The time when the operation was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The time when the operation ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public DateTimeOffset? EndTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeConnectorOperationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectorArn.ValueEquals(other.ConnectorArn)
            && ConnectorOperationArn.ValueEquals(other.ConnectorOperationArn)
            && ConnectorOperationState.ValueEquals(other.ConnectorOperationState)
            && ConnectorOperationType.ValueEquals(other.ConnectorOperationType)
            && OperationSteps.ValueEquals(other.OperationSteps)
            && OriginWorkerSetting.ValueEquals(other.OriginWorkerSetting)
            && OriginConnectorConfiguration.ValueEquals(other.OriginConnectorConfiguration)
            && TargetWorkerSetting.ValueEquals(other.TargetWorkerSetting)
            && TargetConnectorConfiguration.ValueEquals(other.TargetConnectorConfiguration)
            && ErrorInfo.ValueEquals(other.ErrorInfo)
            && CreationTime.ValueEquals(other.CreationTime)
            && EndTime.ValueEquals(other.EndTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectorArn);
        hash.AddValue(ConnectorOperationArn);
        hash.AddValue(ConnectorOperationState);
        hash.AddValue(ConnectorOperationType);
        hash.AddValue(OperationSteps);
        hash.AddValue(OriginWorkerSetting);
        hash.AddValue(OriginConnectorConfiguration);
        hash.AddValue(TargetWorkerSetting);
        hash.AddValue(TargetConnectorConfiguration);
        hash.AddValue(ErrorInfo);
        hash.AddValue(CreationTime);
        hash.AddValue(EndTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
