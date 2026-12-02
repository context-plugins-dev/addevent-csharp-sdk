using System;
using System.Text.Json.Serialization;
using Addevent.Core.Enum;

namespace Addevent.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SortByCalendarAndEventCalendarsApi>))]
public sealed record SortByCalendarAndEventCalendarsApi : OpenStringEnum<SortByCalendarAndEventCalendarsApi>
{
    private SortByCalendarAndEventCalendarsApi(string value) : base(value)
    {
    }

    public static readonly SortByCalendarAndEventCalendarsApi Created = new("created");

    public static readonly SortByCalendarAndEventCalendarsApi Title = new("title");

    public TResult Match<TResult>(Func<TResult> onCreated, Func<TResult> onTitle, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Title => onTitle(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated, Action onTitle, Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Title) onTitle();
        else otherwise(Value);
    }
}
