using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record DestinationTable
{
    /// <summary>
    /// The name of the destination namespace (database) in the AWS Glue Data Catalog.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationDatabaseName")]
    public string? DestinationDatabaseName { get; init; }

    /// <summary>
    /// The name of the destination Apache Iceberg table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationTableName")]
    public string? DestinationTableName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartitionSpec")]
    public PartitionSpec? PartitionSpec { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
