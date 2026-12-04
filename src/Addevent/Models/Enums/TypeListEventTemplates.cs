using System;
using System.Text.Json.Serialization;
using Addevent.Core.Enum;

namespace Addevent.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeListEventTemplates>))]
public sealed class TypeListEventTemplates : OpenStringEnum<TypeListEventTemplates>
{
    private TypeListEventTemplates(string value) : base(value)
    {
    }

    public static readonly TypeListEventTemplates EventLanding = new("event-landing");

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
