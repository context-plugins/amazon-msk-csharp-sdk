using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// Intelligent rebalancing status. The default intelligent rebalancing status is ACTIVE for all new Express-based clusters.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusManagedStreamingForKafkaClustersApi>))]
public sealed class StatusManagedStreamingForKafkaClustersApi : OpenStringEnum<StatusManagedStreamingForKafkaClustersApi>
{
    private StatusManagedStreamingForKafkaClustersApi(string value) : base(value)
    {
    }

    public static readonly StatusManagedStreamingForKafkaClustersApi Paused = new("PAUSED");

    public static readonly StatusManagedStreamingForKafkaClustersApi Active = new("ACTIVE");

    public TResult Match<TResult>(Func<TResult> onPaused, Func<TResult> onActive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Paused => onPaused(),
            _ when this == Active => onActive(),
            _ => otherwise(Value)
        };

    public void Match(Action onPaused, Action onActive, Action<string> otherwise)
    {
        if (this == Paused) onPaused();
        else if (this == Active) onActive();
        else otherwise(Value);
    }
}
