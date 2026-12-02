using Addevent.Models;

namespace Addevent.Requests.Calendars;

/// <summary>
/// The inputs of the CreateCalendar operation.
/// </summary>
public sealed record CreateCalendarRequest
{
    public required CalendarInput Body { get; init; }
}
