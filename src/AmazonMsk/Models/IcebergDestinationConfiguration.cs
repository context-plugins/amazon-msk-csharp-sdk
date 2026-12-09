using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;
using AmazonMsk.Models.Enums;

namespace AmazonMsk.Models;

public record IcebergDestinationConfiguration
{
    /// <summary>
    /// Whether the destination is append-only. Must be true; updates and deletes are not supported.
    /// </summary>
    [JsonPropertyName("AppendOnly")]
    public required bool AppendOnly { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Catalog")]
    public Catalog? Catalog { get; init; }

    /// <summary>
    /// The maximum time, in seconds, that records buffer in MSK before being flushed to the destination. Allowed range: 300 to 900. Default: 600.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataFreshnessInSeconds")]
    public int? DataFreshnessInSeconds { get; init; }

    [JsonPropertyName("DeadLetterQueueS3")]
    public required DeadLetterQueueS3 DeadLetterQueueS3
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The destination Iceberg tables. Currently exactly one table must be specified.
    /// </summary>
    [JsonPropertyName("DestinationTableList")]
    public required IReadOnlyList<DestinationTable> DestinationTableList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("SchemaEvolution")]
    public required SchemaEvolution SchemaEvolution
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that MSK assumes to access the destination table, the AWS Glue Data Catalog, and the dead-letter Amazon S3 bucket.
    /// </summary>
    [JsonPropertyName("ServiceExecutionRoleArn")]
    public required string ServiceExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("TableCreation")]
    public required TableCreation TableCreation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The compression codec for Iceberg table data files. Defaults to ZSTD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompressionType")]
    public CompressionType? CompressionType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IcebergDestinationConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AppendOnly.ValueEquals(other.AppendOnly)
            && Catalog.ValueEquals(other.Catalog)
            && DataFreshnessInSeconds.ValueEquals(other.DataFreshnessInSeconds)
            && DeadLetterQueueS3.ValueEquals(other.DeadLetterQueueS3)
            && DestinationTableList.ValueEquals(other.DestinationTableList)
            && SchemaEvolution.ValueEquals(other.SchemaEvolution)
            && ServiceExecutionRoleArn.ValueEquals(other.ServiceExecutionRoleArn)
            && TableCreation.ValueEquals(other.TableCreation)
            && CompressionType.ValueEquals(other.CompressionType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AppendOnly);
        hash.AddValue(Catalog);
        hash.AddValue(DataFreshnessInSeconds);
        hash.AddValue(DeadLetterQueueS3);
        hash.AddValue(DestinationTableList);
        hash.AddValue(SchemaEvolution);
        hash.AddValue(ServiceExecutionRoleArn);
        hash.AddValue(TableCreation);
        hash.AddValue(CompressionType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
