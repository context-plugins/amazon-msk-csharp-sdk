using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// How client credentials are sent to the identity provider. Valid values are POST, BASIC, or NONE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TokenEndpointAuthenticationMethod>))]
public sealed class TokenEndpointAuthenticationMethod : OpenStringEnum<TokenEndpointAuthenticationMethod>
{
    private TokenEndpointAuthenticationMethod(string value) : base(value)
    {
    }

    public static readonly TokenEndpointAuthenticationMethod Post = new("POST");

    public static readonly TokenEndpointAuthenticationMethod Basic = new("BASIC");

    public static readonly TokenEndpointAuthenticationMethod None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onPost,
        Func<TResult> onBasic,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Post => onPost(),
            _ when this == Basic => onBasic(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onPost, Action onBasic, Action onNone, Action<string> otherwise)
    {
        if (this == Post) onPost();
        else if (this == Basic) onBasic();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
