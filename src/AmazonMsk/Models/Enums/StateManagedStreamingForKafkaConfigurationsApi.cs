using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The state of the configuration. The possible states are ACTIVE, DELETING, and DELETE_FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateManagedStreamingForKafkaConfigurationsApi>))]
public sealed class StateManagedStreamingForKafkaConfigurationsApi : OpenStringEnum<StateManagedStreamingForKafkaConfigurationsApi>
{
    private StateManagedStreamingForKafkaConfigurationsApi(string value) : base(value)
    {
    }

    public static readonly StateManagedStreamingForKafkaConfigurationsApi Active = new("ACTIVE");

    public static readonly StateManagedStreamingForKafkaConfigurationsApi Deleting = new("DELETING");

    public static readonly StateManagedStreamingForKafkaConfigurationsApi DeleteFailed = new("DELETE_FAILED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onDeleting,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Deleting => onDeleting(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDeleting, Action onDeleteFailed, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Deleting) onDeleting();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
