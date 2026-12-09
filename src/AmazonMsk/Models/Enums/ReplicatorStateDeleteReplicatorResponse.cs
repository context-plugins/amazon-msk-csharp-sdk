using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The state of the replicator.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReplicatorStateDeleteReplicatorResponse>))]
public sealed class ReplicatorStateDeleteReplicatorResponse : OpenStringEnum<ReplicatorStateDeleteReplicatorResponse>
{
    private ReplicatorStateDeleteReplicatorResponse(string value) : base(value)
    {
    }

    public static readonly ReplicatorStateDeleteReplicatorResponse Running = new("RUNNING");

    public static readonly ReplicatorStateDeleteReplicatorResponse Creating = new("CREATING");

    public static readonly ReplicatorStateDeleteReplicatorResponse Updating = new("UPDATING");

    public static readonly ReplicatorStateDeleteReplicatorResponse Deleting = new("DELETING");

    public static readonly ReplicatorStateDeleteReplicatorResponse Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onRunning,
        Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning,
        Action onCreating,
        Action onUpdating,
        Action onDeleting,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
