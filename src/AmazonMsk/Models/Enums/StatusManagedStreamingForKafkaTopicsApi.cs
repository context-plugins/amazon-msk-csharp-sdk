using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The status of the topic creation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusManagedStreamingForKafkaTopicsApi>))]
public sealed class StatusManagedStreamingForKafkaTopicsApi : OpenStringEnum<StatusManagedStreamingForKafkaTopicsApi>
{
    private StatusManagedStreamingForKafkaTopicsApi(string value) : base(value)
    {
    }

    public static readonly StatusManagedStreamingForKafkaTopicsApi Creating = new("CREATING");

    public static readonly StatusManagedStreamingForKafkaTopicsApi Updating = new("UPDATING");

    public static readonly StatusManagedStreamingForKafkaTopicsApi Deleting = new("DELETING");

    public static readonly StatusManagedStreamingForKafkaTopicsApi Active = new("ACTIVE");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onActive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Active => onActive(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onUpdating,
        Action onDeleting,
        Action onActive,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Active) onActive();
        else otherwise(Value);
    }
}
