using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// State of the Vpc Connection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateManagedStreamingForKafkaOperationsApi>))]
public sealed class StateManagedStreamingForKafkaOperationsApi : OpenStringEnum<StateManagedStreamingForKafkaOperationsApi>
{
    private StateManagedStreamingForKafkaOperationsApi(string value) : base(value)
    {
    }

    public static readonly StateManagedStreamingForKafkaOperationsApi Creating = new("CREATING");

    public static readonly StateManagedStreamingForKafkaOperationsApi Available = new("AVAILABLE");

    public static readonly StateManagedStreamingForKafkaOperationsApi Inactive = new("INACTIVE");

    public static readonly StateManagedStreamingForKafkaOperationsApi Deactivating = new("DEACTIVATING");

    public static readonly StateManagedStreamingForKafkaOperationsApi Deleting = new("DELETING");

    public static readonly StateManagedStreamingForKafkaOperationsApi Failed = new("FAILED");

    public static readonly StateManagedStreamingForKafkaOperationsApi Rejected = new("REJECTED");

    public static readonly StateManagedStreamingForKafkaOperationsApi Rejecting = new("REJECTING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onAvailable,
        Func<TResult> onInactive,
        Func<TResult> onDeactivating,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<TResult> onRejected,
        Func<TResult> onRejecting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Available => onAvailable(),
            _ when this == Inactive => onInactive(),
            _ when this == Deactivating => onDeactivating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ when this == Rejected => onRejected(),
            _ when this == Rejecting => onRejecting(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onAvailable,
        Action onInactive,
        Action onDeactivating,
        Action onDeleting,
        Action onFailed,
        Action onRejected,
        Action onRejecting,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Available) onAvailable();
        else if (this == Inactive) onInactive();
        else if (this == Deactivating) onDeactivating();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else if (this == Rejected) onRejected();
        else if (this == Rejecting) onRejecting();
        else otherwise(Value);
    }
}
