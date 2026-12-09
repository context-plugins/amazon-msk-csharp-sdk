using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// Specifies which metrics are gathered for the MSK cluster. This property has the following possible values: DEFAULT, PER_BROKER, PER_TOPIC_PER_BROKER, and PER_TOPIC_PER_PARTITION. For a list of the metrics associated with each of these levels of monitoring, see Monitoring.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EnhancedMonitoringClusterInfo>))]
public sealed class EnhancedMonitoringClusterInfo : OpenStringEnum<EnhancedMonitoringClusterInfo>
{
    private EnhancedMonitoringClusterInfo(string value) : base(value)
    {
    }

    public static readonly EnhancedMonitoringClusterInfo Default = new("DEFAULT");

    public static readonly EnhancedMonitoringClusterInfo PerBroker = new("PER_BROKER");

    public static readonly EnhancedMonitoringClusterInfo PerTopicPerBroker = new("PER_TOPIC_PER_BROKER");

    public static readonly EnhancedMonitoringClusterInfo PerTopicPerPartition = new("PER_TOPIC_PER_PARTITION");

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
