using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record V1ClustersConfigurationRequest
{
    [JsonPropertyName("ConfigurationInfo")]
    public required ConfigurationInfo ConfigurationInfo
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the cluster that needs to be updated.
    /// </summary>
    [JsonPropertyName("CurrentVersion")]
    public required string CurrentVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
