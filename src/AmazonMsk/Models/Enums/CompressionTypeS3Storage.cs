using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The compression codec applied to delivered Amazon S3 objects.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CompressionTypeS3Storage>))]
public sealed class CompressionTypeS3Storage : OpenStringEnum<CompressionTypeS3Storage>
{
    private CompressionTypeS3Storage(string value) : base(value)
    {
    }

    public static readonly CompressionTypeS3Storage None = new("NONE");

    public static readonly CompressionTypeS3Storage Gzip = new("GZIP");

    public static readonly CompressionTypeS3Storage Zstd = new("ZSTD");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onGzip,
        Func<TResult> onZstd,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Gzip => onGzip(),
            _ when this == Zstd => onZstd(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onGzip, Action onZstd, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Gzip) onGzip();
        else if (this == Zstd) onZstd();
        else otherwise(Value);
    }
}
