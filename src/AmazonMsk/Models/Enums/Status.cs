using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The current lifecycle state of the channel.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Creating = new("CREATING");

    public static readonly Status Active = new("ACTIVE");

    public static readonly Status Updating = new("UPDATING");

    public static readonly Status Deleting = new("DELETING");

    public static readonly Status Failed = new("FAILED");

    public static readonly Status Suspending = new("SUSPENDING");

    public static readonly Status Suspended = new("SUSPENDED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<TResult> onSuspending,
        Func<TResult> onSuspended,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ when this == Suspending => onSuspending(),
            _ when this == Suspended => onSuspended(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onUpdating,
        Action onDeleting,
        Action onFailed,
        Action onSuspending,
        Action onSuspended,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else if (this == Suspending) onSuspending();
        else if (this == Suspended) onSuspended();
        else otherwise(Value);
    }
}
