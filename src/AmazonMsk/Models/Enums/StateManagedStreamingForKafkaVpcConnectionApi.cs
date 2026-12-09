using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The State of Vpc Connection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateManagedStreamingForKafkaVpcConnectionApi>))]
public sealed class StateManagedStreamingForKafkaVpcConnectionApi : OpenStringEnum<StateManagedStreamingForKafkaVpcConnectionApi>
{
    private StateManagedStreamingForKafkaVpcConnectionApi(string value) : base(value)
    {
    }

    public static readonly StateManagedStreamingForKafkaVpcConnectionApi Creating = new("CREATING");

    public static readonly StateManagedStreamingForKafkaVpcConnectionApi Available = new("AVAILABLE");

    public static readonly StateManagedStreamingForKafkaVpcConnectionApi Inactive = new("INACTIVE");

    public static readonly StateManagedStreamingForKafkaVpcConnectionApi Deactivating = new("DEACTIVATING");

    public static readonly StateManagedStreamingForKafkaVpcConnectionApi Deleting = new("DELETING");

    public static readonly StateManagedStreamingForKafkaVpcConnectionApi Failed = new("FAILED");

    public static readonly StateManagedStreamingForKafkaVpcConnectionApi Rejected = new("REJECTED");

    public static readonly StateManagedStreamingForKafkaVpcConnectionApi Rejecting = new("REJECTING");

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
