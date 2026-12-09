using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record DescribeChannelResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the channel.
    /// </summary>
    [JsonPropertyName("ChannelArn")]
    public required string ChannelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the channel.
    /// </summary>
    [JsonPropertyName("ChannelName")]
    public required string ChannelName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionConfiguration")]
    public EncryptionConfiguration? EncryptionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IcebergDestinationConfiguration")]
    public IcebergDestinationConfiguration? IcebergDestinationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3DestinationConfiguration")]
    public S3DestinationConfiguration? S3DestinationConfiguration { get; init; }

    /// <summary>
    /// The current lifecycle state of the channel.
    /// </summary>
    [JsonPropertyName("Status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of destination configured for the channel.
    /// </summary>
    [JsonPropertyName("DestinationType")]
    public required DestinationType DestinationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when the channel was created.
    /// </summary>
    [JsonPropertyName("CreationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// The list of topic configurations for the channel.
    /// </summary>
    [JsonPropertyName("TopicConfigurationList")]
    public required IReadOnlyList<TopicConfiguration> TopicConfigurationList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoggingInfo")]
    public ChannelLoggingInfo? LoggingInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateInfo")]
    public ChannelStateInfo? StateInfo { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the in-flight cluster operation. Returned only while the channel is in CREATING, UPDATING, or DELETING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterOperationArn")]
    public string? ClusterOperationArn { get; init; }

    /// <summary>
    /// The tags attached to the channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeChannelResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ChannelArn.ValueEquals(other.ChannelArn)
            && ChannelName.ValueEquals(other.ChannelName)
            && EncryptionConfiguration.ValueEquals(other.EncryptionConfiguration)
            && IcebergDestinationConfiguration.ValueEquals(other.IcebergDestinationConfiguration)
            && S3DestinationConfiguration.ValueEquals(other.S3DestinationConfiguration)
            && Status.ValueEquals(other.Status)
            && DestinationType.ValueEquals(other.DestinationType)
            && CreationTime.ValueEquals(other.CreationTime)
            && TopicConfigurationList.ValueEquals(other.TopicConfigurationList)
            && LoggingInfo.ValueEquals(other.LoggingInfo)
            && StateInfo.ValueEquals(other.StateInfo)
            && ClusterOperationArn.ValueEquals(other.ClusterOperationArn)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ChannelArn);
        hash.AddValue(ChannelName);
        hash.AddValue(EncryptionConfiguration);
        hash.AddValue(IcebergDestinationConfiguration);
        hash.AddValue(S3DestinationConfiguration);
        hash.AddValue(Status);
        hash.AddValue(DestinationType);
        hash.AddValue(CreationTime);
        hash.AddValue(TopicConfigurationList);
        hash.AddValue(LoggingInfo);
        hash.AddValue(StateInfo);
        hash.AddValue(ClusterOperationArn);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
