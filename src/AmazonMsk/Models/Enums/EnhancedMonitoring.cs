using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// Specifies the level of monitoring for the MSK cluster. The possible values are DEFAULT, PER_BROKER, PER_TOPIC_PER_BROKER, and PER_TOPIC_PER_PARTITION.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EnhancedMonitoring>))]
public sealed class EnhancedMonitoring : OpenStringEnum<EnhancedMonitoring>
{
    private EnhancedMonitoring(string value) : base(value)
    {
    }

    public static readonly EnhancedMonitoring Default = new("DEFAULT");

    public static readonly EnhancedMonitoring PerBroker = new("PER_BROKER");

    public static readonly EnhancedMonitoring PerTopicPerBroker = new("PER_TOPIC_PER_BROKER");

    public static readonly EnhancedMonitoring PerTopicPerPartition = new("PER_TOPIC_PER_PARTITION");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onPerBroker,
        Func<TResult> onPerTopicPerBroker,
        Func<TResult> onPerTopicPerPartition,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == PerBroker => onPerBroker(),
            _ when this == PerTopicPerBroker => onPerTopicPerBroker(),
            _ when this == PerTopicPerPartition => onPerTopicPerPartition(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault,
        Action onPerBroker,
        Action onPerTopicPerBroker,
        Action onPerTopicPerPartition,
        Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == PerBroker) onPerBroker();
        else if (this == PerTopicPerBroker) onPerTopicPerBroker();
        else if (this == PerTopicPerPartition) onPerTopicPerPartition();
        else otherwise(Value);
    }
}
