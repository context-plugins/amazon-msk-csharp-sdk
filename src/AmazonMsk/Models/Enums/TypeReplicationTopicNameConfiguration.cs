using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// The type of replicated topic name.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeReplicationTopicNameConfiguration>))]
public sealed class TypeReplicationTopicNameConfiguration : OpenStringEnum<TypeReplicationTopicNameConfiguration>
{
    private TypeReplicationTopicNameConfiguration(string value) : base(value)
    {
    }

    public static readonly TypeReplicationTopicNameConfiguration PrefixedWithSourceClusterAlias = new(
        "PREFIXED_WITH_SOURCE_CLUSTER_ALIAS");

    public static readonly TypeReplicationTopicNameConfiguration Identical = new("IDENTICAL");

    public TResult Match<TResult>(Func<TResult> onPrefixedWithSourceClusterAlias,
        Func<TResult> onIdentical,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PrefixedWithSourceClusterAlias => onPrefixedWithSourceClusterAlias(),
            _ when this == Identical => onIdentical(),
            _ => otherwise(Value)
        };

    public void Match(Action onPrefixedWithSourceClusterAlias, Action onIdentical, Action<string> otherwise)
    {
        if (this == PrefixedWithSourceClusterAlias) onPrefixedWithSourceClusterAlias();
        else if (this == Identical) onIdentical();
        else otherwise(Value);
    }
}
