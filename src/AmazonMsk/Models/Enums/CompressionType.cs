using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The compression codec for Iceberg table data files. Defaults to ZSTD.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CompressionType>))]
public sealed class CompressionType : OpenStringEnum<CompressionType>
{
    private CompressionType(string value) : base(value)
    {
    }

    public static readonly CompressionType Zstd = new("ZSTD");

    public static readonly CompressionType Snappy = new("SNAPPY");

    public TResult Match<TResult>(Func<TResult> onZstd, Func<TResult> onSnappy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Zstd => onZstd(),
            _ when this == Snappy => onSnappy(),
            _ => otherwise(Value)
        };

    public void Match(Action onZstd, Action onSnappy, Action<string> otherwise)
    {
        if (this == Zstd) onZstd();
        else if (this == Snappy) onSnappy();
        else otherwise(Value);
    }
}
