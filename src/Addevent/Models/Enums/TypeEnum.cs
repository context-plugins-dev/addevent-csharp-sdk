using System;
using System.Text.Json.Serialization;
using Addevent.Core.Enum;

namespace Addevent.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed record TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum CalendarLanding = new("calendar-landing");

    public static readonly TypeEnum CalendarEmbed = new("calendar-embed");

    public TResult Match<TResult>(Func<TResult> onCalendarLanding,
        Func<TResult> onCalendarEmbed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CalendarLanding => onCalendarLanding(),
            _ when this == CalendarEmbed => onCalendarEmbed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCalendarLanding, Action onCalendarEmbed, Action<string> otherwise)
    {
        if (this == CalendarLanding) onCalendarLanding();
        else if (this == CalendarEmbed) onCalendarEmbed();
        else otherwise(Value);
    }
}
