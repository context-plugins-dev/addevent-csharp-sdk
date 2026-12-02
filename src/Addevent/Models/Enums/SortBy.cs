using System;
using System.Text.Json.Serialization;
using Addevent.Core.Enum;

namespace Addevent.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SortBy>))]
public sealed record SortBy : OpenStringEnum<SortBy>
{
    private SortBy(string value) : base(value)
    {
    }

    public static readonly SortBy Created = new("created");

    public static readonly SortBy Synced = new("synced");

    public static readonly SortBy CalendarId = new("calendar_id");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onSynced,
        Func<TResult> onCalendarId,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Synced => onSynced(),
            _ when this == CalendarId => onCalendarId(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated, Action onSynced, Action onCalendarId, Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Synced) onSynced();
        else if (this == CalendarId) onCalendarId();
        else otherwise(Value);
    }
}
