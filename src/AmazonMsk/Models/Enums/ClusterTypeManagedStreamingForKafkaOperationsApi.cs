using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// Type of the backend cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ClusterTypeManagedStreamingForKafkaOperationsApi>))]
public sealed class ClusterTypeManagedStreamingForKafkaOperationsApi : OpenStringEnum<ClusterTypeManagedStreamingForKafkaOperationsApi>
{
    private ClusterTypeManagedStreamingForKafkaOperationsApi(string value) : base(value)
    {
    }

    public static readonly ClusterTypeManagedStreamingForKafkaOperationsApi Provisioned = new("PROVISIONED");

    public static readonly ClusterTypeManagedStreamingForKafkaOperationsApi Serverless = new("SERVERLESS");

    public TResult Match<TResult>(Func<TResult> onProvisioned,
        Func<TResult> onServerless,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Provisioned => onProvisioned(),
            _ when this == Serverless => onServerless(),
            _ => otherwise(Value)
        };

    public void Match(Action onProvisioned, Action onServerless, Action<string> otherwise)
    {
        if (this == Provisioned) onProvisioned();
        else if (this == Serverless) onServerless();
        else otherwise(Value);
    }
}
