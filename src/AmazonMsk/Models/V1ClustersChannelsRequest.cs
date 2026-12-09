using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record V1ClustersChannelsRequest
{
    /// <summary>
    /// The name of the channel. Must be unique within the cluster.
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
    /// The tags attached to the channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The list of topic configurations for the channel. Currently exactly one topic must be specified.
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1ClustersChannelsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ChannelName.ValueEquals(other.ChannelName)
            && EncryptionConfiguration.ValueEquals(other.EncryptionConfiguration)
            && IcebergDestinationConfiguration.ValueEquals(other.IcebergDestinationConfiguration)
            && S3DestinationConfiguration.ValueEquals(other.S3DestinationConfiguration)
            && Tags.ValueEquals(other.Tags)
            && TopicConfigurationList.ValueEquals(other.TopicConfigurationList)
            && LoggingInfo.ValueEquals(other.LoggingInfo)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ChannelName);
        hash.AddValue(EncryptionConfiguration);
        hash.AddValue(IcebergDestinationConfiguration);
        hash.AddValue(S3DestinationConfiguration);
        hash.AddValue(Tags);
        hash.AddValue(TopicConfigurationList);
        hash.AddValue(LoggingInfo);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
