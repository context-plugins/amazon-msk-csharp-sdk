using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The state of the cluster. The possible states are ACTIVE, CREATING, DELETING, FAILED, HEALING, MAINTENANCE, REBOOTING_BROKER, and UPDATING.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed class State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State Active = new("ACTIVE");

    public static readonly State Creating = new("CREATING");

    public static readonly State Deleting = new("DELETING");

    public static readonly State Failed = new("FAILED");

    public static readonly State Healing = new("HEALING");

    public static readonly State Maintenance = new("MAINTENANCE");

    public static readonly State RebootingBroker = new("REBOOTING_BROKER");

    public static readonly State Updating = new("UPDATING");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onCreating,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<TResult> onHealing,
        Func<TResult> onMaintenance,
        Func<TResult> onRebootingBroker,
        Func<TResult> onUpdating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Creating => onCreating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ when this == Healing => onHealing(),
            _ when this == Maintenance => onMaintenance(),
            _ when this == RebootingBroker => onRebootingBroker(),
            _ when this == Updating => onUpdating(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onCreating,
        Action onDeleting,
        Action onFailed,
        Action onHealing,
        Action onMaintenance,
        Action onRebootingBroker,
        Action onUpdating,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Creating) onCreating();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else if (this == Healing) onHealing();
        else if (this == Maintenance) onMaintenance();
        else if (this == RebootingBroker) onRebootingBroker();
        else if (this == Updating) onUpdating();
        else otherwise(Value);
    }
}
