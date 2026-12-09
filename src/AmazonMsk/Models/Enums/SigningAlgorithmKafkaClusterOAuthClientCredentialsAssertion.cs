using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The signing algorithm for the JWT client assertion.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SigningAlgorithmKafkaClusterOAuthClientCredentialsAssertion>))]
public sealed class SigningAlgorithmKafkaClusterOAuthClientCredentialsAssertion : OpenStringEnum<SigningAlgorithmKafkaClusterOAuthClientCredentialsAssertion>
{
    private SigningAlgorithmKafkaClusterOAuthClientCredentialsAssertion(string value) : base(value)
    {
    }

    public static readonly SigningAlgorithmKafkaClusterOAuthClientCredentialsAssertion Rs256 = new("RS256");

    public static readonly SigningAlgorithmKafkaClusterOAuthClientCredentialsAssertion Es384 = new("ES384");

    public TResult Match<TResult>(Func<TResult> onRs256, Func<TResult> onEs384, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rs256 => onRs256(),
            _ when this == Es384 => onEs384(),
            _ => otherwise(Value)
        };

    public void Match(Action onRs256, Action onEs384, Action<string> otherwise)
    {
        if (this == Rs256) onRs256();
        else if (this == Es384) onEs384();
        else otherwise(Value);
    }
}
