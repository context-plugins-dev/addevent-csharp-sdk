using System;
using System.Text.Json.Serialization;
using Addevent.Core.Enum;

namespace Addevent.Models.Enums;

/// <summary>
/// The day of the week that the calendar starts on. Values are <c>sunday</c> or <c>monday</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WeekdayBegin>))]
public sealed record WeekdayBegin : OpenStringEnum<WeekdayBegin>
{
    private WeekdayBegin(string value) : base(value)
    {
    }

    public static readonly WeekdayBegin Sunday = new("sunday");

    public static readonly WeekdayBegin Monday = new("monday");

    public TResult Match<TResult>(Func<TResult> onSunday, Func<TResult> onMonday, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sunday => onSunday(),
            _ when this == Monday => onMonday(),
            _ => otherwise(Value)
        };

    public void Match(Action onSunday, Action onMonday, Action<string> otherwise)
    {
        if (this == Sunday) onSunday();
        else if (this == Monday) onMonday();
        else otherwise(Value);
    }
}
