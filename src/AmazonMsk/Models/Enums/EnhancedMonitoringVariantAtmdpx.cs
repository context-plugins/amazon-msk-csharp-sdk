using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// Specifies which Apache Kafka metrics Amazon MSK gathers and sends to Amazon CloudWatch for this cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EnhancedMonitoringVariantAtmdpx>))]
public sealed class EnhancedMonitoringVariantAtmdpx : OpenStringEnum<EnhancedMonitoringVariantAtmdpx>
{
    private EnhancedMonitoringVariantAtmdpx(string value) : base(value)
    {
    }

    public static readonly EnhancedMonitoringVariantAtmdpx Default = new("DEFAULT");

    public static readonly EnhancedMonitoringVariantAtmdpx PerBroker = new("PER_BROKER");

    public static readonly EnhancedMonitoringVariantAtmdpx PerTopicPerBroker = new("PER_TOPIC_PER_BROKER");

    public static readonly EnhancedMonitoringVariantAtmdpx PerTopicPerPartition = new("PER_TOPIC_PER_PARTITION");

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
