using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusManagedStreamingForKafkaKafkaVersionsApi>))]
public sealed class StatusManagedStreamingForKafkaKafkaVersionsApi : OpenStringEnum<StatusManagedStreamingForKafkaKafkaVersionsApi>
{
    private StatusManagedStreamingForKafkaKafkaVersionsApi(string value) : base(value)
    {
    }

    public static readonly StatusManagedStreamingForKafkaKafkaVersionsApi Active = new("ACTIVE");

    public static readonly StatusManagedStreamingForKafkaKafkaVersionsApi Deprecated = new("DEPRECATED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onDeprecated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Deprecated => onDeprecated(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDeprecated, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Deprecated) onDeprecated();
        else otherwise(Value);
    }
}
