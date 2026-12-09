using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// Indicates the encryption setting for data in transit between clients and brokers. The following are the possible values. TLS means that client-broker communication is enabled with TLS only. TLS_PLAINTEXT means that client-broker communication is enabled for both TLS-encrypted, as well as plaintext data. PLAINTEXT means that client-broker communication is enabled in plaintext only. The default value is TLS_PLAINTEXT.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ClientBroker>))]
public sealed class ClientBroker : OpenStringEnum<ClientBroker>
{
    private ClientBroker(string value) : base(value)
    {
    }

    public static readonly ClientBroker Tls = new("TLS");

    public static readonly ClientBroker TlsPlaintext = new("TLS_PLAINTEXT");

    public static readonly ClientBroker Plaintext = new("PLAINTEXT");

    public TResult Match<TResult>(Func<TResult> onTls,
        Func<TResult> onTlsPlaintext,
        Func<TResult> onPlaintext,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Tls => onTls(),
            _ when this == TlsPlaintext => onTlsPlaintext(),
            _ when this == Plaintext => onPlaintext(),
            _ => otherwise(Value)
        };

    public void Match(Action onTls, Action onTlsPlaintext, Action onPlaintext, Action<string> otherwise)
    {
        if (this == Tls) onTls();
        else if (this == TlsPlaintext) onTlsPlaintext();
        else if (this == Plaintext) onPlaintext();
        else otherwise(Value);
    }
}
