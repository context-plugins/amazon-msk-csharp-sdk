using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// Controls storage mode for supported storage tiers.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StorageModeV1ClustersStorageRequest>))]
public sealed class StorageModeV1ClustersStorageRequest : OpenStringEnum<StorageModeV1ClustersStorageRequest>
{
    private StorageModeV1ClustersStorageRequest(string value) : base(value)
    {
    }

    public static readonly StorageModeV1ClustersStorageRequest Local = new("LOCAL");

    public static readonly StorageModeV1ClustersStorageRequest Tiered = new("TIERED");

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
