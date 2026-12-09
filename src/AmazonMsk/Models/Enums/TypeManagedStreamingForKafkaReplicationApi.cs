using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The type of replication starting position.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeManagedStreamingForKafkaReplicationApi>))]
public sealed class TypeManagedStreamingForKafkaReplicationApi : OpenStringEnum<TypeManagedStreamingForKafkaReplicationApi>
{
    private TypeManagedStreamingForKafkaReplicationApi(string value) : base(value)
    {
    }

    public static readonly TypeManagedStreamingForKafkaReplicationApi Latest = new("LATEST");

    public static readonly TypeManagedStreamingForKafkaReplicationApi Earliest = new("EARLIEST");

    public TResult Match<TResult>(Func<TResult> onLatest, Func<TResult> onEarliest, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Latest => onLatest(),
            _ when this == Earliest => onEarliest(),
            _ => otherwise(Value)
        };

    public void Match(Action onLatest, Action onEarliest, Action<string> otherwise)
    {
        if (this == Latest) onLatest();
        else if (this == Earliest) onEarliest();
        else otherwise(Value);
    }
}
