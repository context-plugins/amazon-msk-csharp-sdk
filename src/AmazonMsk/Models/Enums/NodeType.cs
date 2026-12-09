using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The node type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NodeType>))]
public sealed class NodeType : OpenStringEnum<NodeType>
{
    private NodeType(string value) : base(value)
    {
    }

    public static readonly NodeType Broker = new("BROKER");

    public TResult Match<TResult>(Func<TResult> onBroker, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Broker => onBroker(),
            _ => otherwise(Value)
        };

    public void Match(Action onBroker, Action<string> otherwise)
    {
        if (this == Broker) onBroker();
        else otherwise(Value);
    }
}
