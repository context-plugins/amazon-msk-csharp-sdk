using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The type of destination configured for the channel.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DestinationType>))]
public sealed class DestinationType : OpenStringEnum<DestinationType>
{
    private DestinationType(string value) : base(value)
    {
    }

    public static readonly DestinationType Iceberg = new("ICEBERG");

    public static readonly DestinationType S3 = new("S3");

    public TResult Match<TResult>(Func<TResult> onIceberg, Func<TResult> onS3, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Iceberg => onIceberg(),
            _ when this == S3 => onS3(),
            _ => otherwise(Value)
        };

    public void Match(Action onIceberg, Action onS3, Action<string> otherwise)
    {
        if (this == Iceberg) onIceberg();
        else if (this == S3) onS3();
        else otherwise(Value);
    }
}
