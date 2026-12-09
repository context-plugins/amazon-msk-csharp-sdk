using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The network type of the cluster, which is IPv4 or DUAL. The DUAL network type uses both IPv4 and IPv6 addresses for your cluster and its resources.By default, a cluster uses the IPv4 network type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetworkType>))]
public sealed class NetworkType : OpenStringEnum<NetworkType>
{
    private NetworkType(string value) : base(value)
    {
    }

    public static readonly NetworkType Ipv4 = new("IPV4");

    public static readonly NetworkType Dual = new("DUAL");

    public TResult Match<TResult>(Func<TResult> onIpv4, Func<TResult> onDual, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ipv4 => onIpv4(),
            _ when this == Dual => onDual(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpv4, Action onDual, Action<string> otherwise)
    {
        if (this == Ipv4) onIpv4();
        else if (this == Dual) onDual();
        else otherwise(Value);
    }
}
