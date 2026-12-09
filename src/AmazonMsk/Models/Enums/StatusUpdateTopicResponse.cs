using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The status of the topic update.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdateTopicResponse>))]
public sealed class StatusUpdateTopicResponse : OpenStringEnum<StatusUpdateTopicResponse>
{
    private StatusUpdateTopicResponse(string value) : base(value)
    {
    }

    public static readonly StatusUpdateTopicResponse Creating = new("CREATING");

    public static readonly StatusUpdateTopicResponse Updating = new("UPDATING");

    public static readonly StatusUpdateTopicResponse Deleting = new("DELETING");

    public static readonly StatusUpdateTopicResponse Active = new("ACTIVE");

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
