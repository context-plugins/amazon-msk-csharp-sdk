using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The deserialization format applied to Apache Kafka record values.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValueConverter>))]
public sealed class ValueConverter : OpenStringEnum<ValueConverter>
{
    private ValueConverter(string value) : base(value)
    {
    }

    public static readonly ValueConverter ByteArray = new("BYTE_ARRAY");

    public static readonly ValueConverter Json = new("JSON");

    public static readonly ValueConverter JsonSchemaGsr = new("JSON_SCHEMA_GSR");

    public static readonly ValueConverter String = new("STRING");

    public TResult Match<TResult>(Func<TResult> onByteArray,
        Func<TResult> onJson,
        Func<TResult> onJsonSchemaGsr,
        Func<TResult> onString,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ByteArray => onByteArray(),
            _ when this == Json => onJson(),
            _ when this == JsonSchemaGsr => onJsonSchemaGsr(),
            _ when this == String => onString(),
            _ => otherwise(Value)
        };

    public void Match(Action onByteArray,
        Action onJson,
        Action onJsonSchemaGsr,
        Action onString,
        Action<string> otherwise)
    {
        if (this == ByteArray) onByteArray();
        else if (this == Json) onJson();
        else if (this == JsonSchemaGsr) onJsonSchemaGsr();
        else if (this == String) onString();
        else otherwise(Value);
    }
}
