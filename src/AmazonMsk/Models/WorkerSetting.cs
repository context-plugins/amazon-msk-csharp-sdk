using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record WorkerSetting
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacity")]
    public CapacityDescription? Capacity { get; init; }

    /// <summary>
    /// Specifies which plugins the connector uses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("plugins")]
    public IReadOnlyList<PluginDescription>? Plugins { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workerConfiguration")]
    public WorkerConfigurationDescription? WorkerConfiguration { get; init; }

    /// <summary>
    /// Specifies whether the connector uses the default worker configuration instead of a custom worker configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("useDefaultWorkerConfiguration")]
    public bool? UseDefaultWorkerConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WorkerSetting? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Capacity.ValueEquals(other.Capacity)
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
        hash.AddValue(Plugins);
        hash.AddValue(WorkerConfiguration);
        hash.AddValue(UseDefaultWorkerConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
