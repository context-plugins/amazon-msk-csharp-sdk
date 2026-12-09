using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record VpcConnectionManagedStreamingForKafkaVpcConnectionApi
{
    /// <summary>
    /// The ARN that identifies the Vpc Connection.
    /// </summary>
    [JsonPropertyName("VpcConnectionArn")]
    public required string VpcConnectionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN that identifies the Cluster which the Vpc Connection belongs to.
    /// </summary>
    [JsonPropertyName("TargetClusterArn")]
    public required string TargetClusterArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Creation time of the Vpc Connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// Information about the auth scheme of Vpc Connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Authentication")]
    public string? Authentication { get; init; }

    /// <summary>
    /// The vpcId that belongs to the Vpc Connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// State of the Vpc Connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateVpcConnection? State { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
