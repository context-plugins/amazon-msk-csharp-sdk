using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// Cluster Type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ClusterType>))]
public sealed class ClusterType : OpenStringEnum<ClusterType>
{
    private ClusterType(string value) : base(value)
    {
    }

    public static readonly ClusterType Provisioned = new("PROVISIONED");

    public static readonly ClusterType Serverless = new("SERVERLESS");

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
