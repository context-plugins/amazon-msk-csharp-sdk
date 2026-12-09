using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The consumer group offset synchronization mode. With LEGACY, offsets are synchronized when producers write to the source cluster. With ENHANCED, consumer offsets are synchronized regardless of producer location. ENHANCED requires a corresponding replicator that replicates data from the target cluster to the source cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConsumerGroupOffsetSyncMode>))]
public sealed class ConsumerGroupOffsetSyncMode : OpenStringEnum<ConsumerGroupOffsetSyncMode>
{
    private ConsumerGroupOffsetSyncMode(string value) : base(value)
    {
    }

    public static readonly ConsumerGroupOffsetSyncMode Legacy = new("LEGACY");

    public static readonly ConsumerGroupOffsetSyncMode Enhanced = new("ENHANCED");

    public TResult Match<TResult>(Func<TResult> onLegacy, Func<TResult> onEnhanced, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Legacy => onLegacy(),
            _ when this == Enhanced => onEnhanced(),
            _ => otherwise(Value)
        };

    public void Match(Action onLegacy, Action onEnhanced, Action<string> otherwise)
    {
        if (this == Legacy) onLegacy();
        else if (this == Enhanced) onEnhanced();
        else otherwise(Value);
    }
}
