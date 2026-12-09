using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The type of the cluster. The possible states are PROVISIONED or SERVERLESS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ClusterTypeCreateClusterV2Response>))]
public sealed class ClusterTypeCreateClusterV2Response : OpenStringEnum<ClusterTypeCreateClusterV2Response>
{
    private ClusterTypeCreateClusterV2Response(string value) : base(value)
    {
    }

    public static readonly ClusterTypeCreateClusterV2Response Provisioned = new("PROVISIONED");

    public static readonly ClusterTypeCreateClusterV2Response Serverless = new("SERVERLESS");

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
