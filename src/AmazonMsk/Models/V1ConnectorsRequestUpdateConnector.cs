using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record V1ConnectorsRequestUpdateConnector
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacity")]
    public CapacityUpdate? Capacity { get; init; }

    /// <summary>
    /// A map of keys to values that represent the configuration for the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorConfiguration")]
    public IReadOnlyDictionary<string, string>? ConnectorConfiguration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Specifies whether the update bypasses connector-level and task-level health checks. If true, the update skips the health checks. The update stays in effect even if the connector or its tasks are unhealthy, and Amazon MSK Connect doesn't roll it back. If false or not specified, the health checks run. If they fail, MSK Connect automatically rolls the connector back to its previous configuration, and the update doesn't take effect. To update a connector that is in the PAUSED state, you must set this parameter to true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("skipHealthValidation")]
    public bool? SkipHealthValidation { get; init; }

    /// <summary>
    /// Amazon MSK Connect does not currently support specifying multiple plugins as a list. To use more than one plugin for your connector, you can create a single custom plugin using a ZIP file that bundles multiple plugins together. Specifies which plugin to use for the connector. You must specify a single-element list containing one customPlugin object. If you don't specify this parameter, the connector keeps its current plugin.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("plugins")]
    public IReadOnlyList<PluginUpdate>? Plugins { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workerConfiguration")]
    public WorkerConfigurationUpdate? WorkerConfiguration { get; init; }

    /// <summary>
    /// Specifies whether to switch the connector to the default worker configuration that Amazon MSK Connect provides. If true, the connector stops using its custom worker configuration and uses the default worker configuration instead. If false or not specified, the connector keeps its current worker configuration. You can't specify both useDefaultWorkerConfiguration and workerConfiguration in the same request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("useDefaultWorkerConfiguration")]
    public bool? UseDefaultWorkerConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1ConnectorsRequestUpdateConnector? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Capacity.ValueEquals(other.Capacity)
            && ConnectorConfiguration.ValueEquals(other.ConnectorConfiguration)
            && SkipHealthValidation.ValueEquals(other.SkipHealthValidation)
            && Plugins.ValueEquals(other.Plugins)
            && WorkerConfiguration.ValueEquals(other.WorkerConfiguration)
            && UseDefaultWorkerConfiguration.ValueEquals(other.UseDefaultWorkerConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Capacity);
        hash.AddValue(ConnectorConfiguration);
        hash.AddValue(SkipHealthValidation);
        hash.AddValue(Plugins);
        hash.AddValue(WorkerConfiguration);
        hash.AddValue(UseDefaultWorkerConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
