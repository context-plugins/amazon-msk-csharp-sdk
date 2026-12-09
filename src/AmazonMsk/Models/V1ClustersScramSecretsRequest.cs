using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record V1ClustersScramSecretsRequest
{
    /// <summary>
    /// List of AWS Secrets Manager secret ARNs.
    /// </summary>
    [JsonPropertyName("SecretArnList")]
    public required IReadOnlyList<string> SecretArnList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1ClustersScramSecretsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SecretArnList.ValueEquals(other.SecretArnList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SecretArnList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
