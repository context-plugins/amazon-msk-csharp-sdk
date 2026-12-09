using System;
using System.Text.Json.Serialization;
using AmazonMsk.Core.Enum;

namespace AmazonMsk.Models.Enums;

/// <summary>
/// Determines if there is an action required from the customer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CustomerActionStatus>))]
public sealed class CustomerActionStatus : OpenStringEnum<CustomerActionStatus>
{
    private CustomerActionStatus(string value) : base(value)
    {
    }

    public static readonly CustomerActionStatus CriticalActionRequired = new("CRITICAL_ACTION_REQUIRED");

    public static readonly CustomerActionStatus ActionRecommended = new("ACTION_RECOMMENDED");

    public static readonly CustomerActionStatus None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onCriticalActionRequired,
        Func<TResult> onActionRecommended,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CriticalActionRequired => onCriticalActionRequired(),
            _ when this == ActionRecommended => onActionRecommended(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onCriticalActionRequired,
        Action onActionRecommended,
        Action onNone,
        Action<string> otherwise)
    {
        if (this == CriticalActionRequired) onCriticalActionRequired();
        else if (this == ActionRecommended) onActionRecommended();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
