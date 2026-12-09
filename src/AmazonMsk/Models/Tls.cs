using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record Tls
{
    /// <summary>
    /// List of ACM Certificate Authority ARNs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateAuthorityArnList")]
    public IReadOnlyList<string>? CertificateAuthorityArnList { get; init; }

    /// <summary>
    /// Specifies whether you want to turn on or turn off TLS authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Tls? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CertificateAuthorityArnList.ValueEquals(other.CertificateAuthorityArnList)
            && Enabled.ValueEquals(other.Enabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CertificateAuthorityArnList);
        hash.AddValue(Enabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
