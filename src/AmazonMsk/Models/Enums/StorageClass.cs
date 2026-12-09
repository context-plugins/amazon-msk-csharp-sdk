using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The Amazon S3 storage class for delivered objects.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StorageClass>))]
public sealed class StorageClass : OpenStringEnum<StorageClass>
{
    private StorageClass(string value) : base(value)
    {
    }

    public static readonly StorageClass Standard = new("STANDARD");

    public static readonly StorageClass IntelligentTiering = new("INTELLIGENT_TIERING");

    public static readonly StorageClass GlacierIr = new("GLACIER_IR");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onIntelligentTiering,
        Func<TResult> onGlacierIr,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == IntelligentTiering => onIntelligentTiering(),
            _ when this == GlacierIr => onGlacierIr(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onIntelligentTiering, Action onGlacierIr, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == IntelligentTiering) onIntelligentTiering();
        else if (this == GlacierIr) onGlacierIr();
        else otherwise(Value);
    }
}
