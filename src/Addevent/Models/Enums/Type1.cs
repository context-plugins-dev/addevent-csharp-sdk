using System;
using System.Text.Json.Serialization;
using Addevent.Core.Enum;

namespace Addevent.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type1>))]
public sealed record Type1 : OpenStringEnum<Type1>
{
    private Type1(string value) : base(value)
    {
    }

    public static readonly Type1 EventLanding = new("event-landing");

    public TResult Match<TResult>(Func<TResult> onEventLanding, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EventLanding => onEventLanding(),
            _ => otherwise(Value)
        };

    public void Match(Action onEventLanding, Action<string> otherwise)
    {
        if (this == EventLanding) onEventLanding();
        else otherwise(Value);
    }
}
