using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The compression type to use when producing records to target cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetCompressionType>))]
public sealed class TargetCompressionType : OpenStringEnum<TargetCompressionType>
{
    private TargetCompressionType(string value) : base(value)
    {
    }

    public static readonly TargetCompressionType None = new("NONE");

    public static readonly TargetCompressionType Gzip = new("GZIP");

    public static readonly TargetCompressionType Snappy = new("SNAPPY");

    public static readonly TargetCompressionType Lz4 = new("LZ4");

    public static readonly TargetCompressionType Zstd = new("ZSTD");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onGzip,
        Func<TResult> onSnappy,
        Func<TResult> onLz4,
        Func<TResult> onZstd,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Gzip => onGzip(),
            _ when this == Snappy => onSnappy(),
            _ when this == Lz4 => onLz4(),
            _ when this == Zstd => onZstd(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onGzip,
        Action onSnappy,
        Action onLz4,
        Action onZstd,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Gzip) onGzip();
        else if (this == Snappy) onSnappy();
        else if (this == Lz4) onLz4();
        else if (this == Zstd) onZstd();
        else otherwise(Value);
    }
}
