using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The SASL/SCRAM authentication mechanism.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mechanism>))]
public sealed class Mechanism : OpenStringEnum<Mechanism>
{
    private Mechanism(string value) : base(value)
    {
    }

    public static readonly Mechanism Sha256 = new("SHA256");

    public static readonly Mechanism Sha512 = new("SHA512");

    public TResult Match<TResult>(Func<TResult> onSha256, Func<TResult> onSha512, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sha256 => onSha256(),
            _ when this == Sha512 => onSha512(),
            _ => otherwise(Value)
        };

    public void Match(Action onSha256, Action onSha512, Action<string> otherwise)
    {
        if (this == Sha256) onSha256();
        else if (this == Sha512) onSha512();
        else otherwise(Value);
    }
}
