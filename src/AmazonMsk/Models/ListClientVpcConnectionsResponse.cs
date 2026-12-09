using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Extensions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record ListClientVpcConnectionsResponse
{
    /// <summary>
    /// List of client VPC connections.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientVpcConnections")]
    public IReadOnlyList<ClientVpcConnection>? ClientVpcConnections { get; init; }

    /// <summary>
    /// The paginated results marker. When the result of a ListClientVpcConnections operation is truncated, the call returns NextToken in the response. To get another batch of configurations, provide this token in your next request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListClientVpcConnectionsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientVpcConnections.ValueEquals(other.ClientVpcConnections)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientVpcConnections);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
