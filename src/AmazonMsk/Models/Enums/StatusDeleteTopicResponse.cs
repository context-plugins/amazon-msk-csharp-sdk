using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The status of the topic deletion.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDeleteTopicResponse>))]
public sealed class StatusDeleteTopicResponse : OpenStringEnum<StatusDeleteTopicResponse>
{
    private StatusDeleteTopicResponse(string value) : base(value)
    {
    }

    public static readonly StatusDeleteTopicResponse Creating = new("CREATING");

    public static readonly StatusDeleteTopicResponse Updating = new("UPDATING");

    public static readonly StatusDeleteTopicResponse Deleting = new("DELETING");

    public static readonly StatusDeleteTopicResponse Active = new("ACTIVE");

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
