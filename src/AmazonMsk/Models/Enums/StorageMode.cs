using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// This controls storage mode for supported storage tiers.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StorageMode>))]
public sealed class StorageMode : OpenStringEnum<StorageMode>
{
    private StorageMode(string value) : base(value)
    {
    }

    public static readonly StorageMode Local = new("LOCAL");

    public static readonly StorageMode Tiered = new("TIERED");

    public TResult Match<TResult>(Func<TResult> onLocal, Func<TResult> onTiered, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Local => onLocal(),
            _ when this == Tiered => onTiered(),
            _ => otherwise(Value)
        };

    public void Match(Action onLocal, Action onTiered, Action<string> otherwise)
    {
        if (this == Local) onLocal();
        else if (this == Tiered) onTiered();
        else otherwise(Value);
    }
}
