using System;
using System.Text.Json.Serialization;
using Addevent.Core.Enum;

namespace Addevent.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SortByCalendarAndEventRsvpAttendeesApi>))]
public sealed record SortByCalendarAndEventRsvpAttendeesApi : OpenStringEnum<SortByCalendarAndEventRsvpAttendeesApi>
{
    private SortByCalendarAndEventRsvpAttendeesApi(string value) : base(value)
    {
    }

    public static readonly SortByCalendarAndEventRsvpAttendeesApi Created = new("created");

    public static readonly SortByCalendarAndEventRsvpAttendeesApi EventId = new("event_id");

    public static readonly SortByCalendarAndEventRsvpAttendeesApi Attending = new("attending");

    public static readonly SortByCalendarAndEventRsvpAttendeesApi Email = new("email");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onEventId,
        Func<TResult> onAttending,
        Func<TResult> onEmail,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == EventId => onEventId(),
            _ when this == Attending => onAttending(),
            _ when this == Email => onEmail(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated, Action onEventId, Action onAttending, Action onEmail, Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == EventId) onEventId();
        else if (this == Attending) onAttending();
        else if (this == Email) onEmail();
        else otherwise(Value);
    }
}
