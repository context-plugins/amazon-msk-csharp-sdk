using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record ConfigurationModel
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the configuration.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when the configuration was created.
    /// </summary>
    [JsonPropertyName("CreationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// The description of the configuration.
    /// </summary>
    [JsonPropertyName("Description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of the versions of Apache Kafka with which you can use this MSK configuration. You can use this configuration for an MSK cluster only if the Apache Kafka version specified for the cluster appears in this array.
    /// </summary>
    [JsonPropertyName("KafkaVersions")]
    public required IReadOnlyList<string> KafkaVersions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("LatestRevision")]
    public required ConfigurationRevision LatestRevision
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the configuration.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The state of the configuration. The possible states are ACTIVE, DELETING, and DELETE_FAILED.
    /// </summary>
    [JsonPropertyName("State")]
    public required StateManagedStreamingForKafkaConfigurationsApi State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConfigurationModel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && CreationTime.ValueEquals(other.CreationTime)
            && Description.ValueEquals(other.Description)
            && KafkaVersions.ValueEquals(other.KafkaVersions)
            && LatestRevision.ValueEquals(other.LatestRevision)
            && Name.ValueEquals(other.Name)
            && State.ValueEquals(other.State)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(CreationTime);
        hash.AddValue(Description);
        hash.AddValue(KafkaVersions);
        hash.AddValue(LatestRevision);
        hash.AddValue(Name);
        hash.AddValue(State);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
