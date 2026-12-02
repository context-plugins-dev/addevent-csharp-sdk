using System;
using System.Text.Json.Serialization;
using Addevent.Core.Enum;

namespace Addevent.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SortByCalendarAndEventEventsApi>))]
public sealed record SortByCalendarAndEventEventsApi : OpenStringEnum<SortByCalendarAndEventEventsApi>
{
    private SortByCalendarAndEventEventsApi(string value) : base(value)
    {
    }

    public static readonly SortByCalendarAndEventEventsApi Created = new("created");

    public static readonly SortByCalendarAndEventEventsApi Title = new("title");

    public static readonly SortByCalendarAndEventEventsApi CalendarId = new("calendar_id");

    public static readonly SortByCalendarAndEventEventsApi DatetimeStart = new("datetime_start");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onTitle,
        Func<TResult> onCalendarId,
        Func<TResult> onDatetimeStart,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Title => onTitle(),
            _ when this == CalendarId => onCalendarId(),
            _ when this == DatetimeStart => onDatetimeStart(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onTitle,
        Action onCalendarId,
        Action onDatetimeStart,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Title) onTitle();
        else if (this == CalendarId) onCalendarId();
        else if (this == DatetimeStart) onDatetimeStart();
        else otherwise(Value);
    }
}
