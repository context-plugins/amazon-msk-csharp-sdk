using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The distribution of broker nodes across Availability Zones. This is an optional parameter. If you don't specify it, Amazon MSK gives it the value DEFAULT. You can also explicitly set this parameter to the value DEFAULT. No other values are currently allowed. Amazon MSK distributes the broker nodes evenly across the Availability Zones that correspond to the subnets you provide when you create the cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BrokerAzDistribution>))]
public sealed class BrokerAzDistribution : OpenStringEnum<BrokerAzDistribution>
{
    private BrokerAzDistribution(string value) : base(value)
    {
    }

    public static readonly BrokerAzDistribution Default = new("DEFAULT");

    public TResult Match<TResult>(Func<TResult> onDefault, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else otherwise(Value);
    }
}
