using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The identity type of the requester that calls the API operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Awsaccount = new("AWSACCOUNT");

    public static readonly TypeEnum Awsservice = new("AWSSERVICE");

    public TResult Match<TResult>(Func<TResult> onAwsaccount,
        Func<TResult> onAwsservice,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsaccount => onAwsaccount(),
            _ when this == Awsservice => onAwsservice(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsaccount, Action onAwsservice, Action<string> otherwise)
    {
        if (this == Awsaccount) onAwsaccount();
        else if (this == Awsservice) onAwsservice();
        else otherwise(Value);
    }
}
