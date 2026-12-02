using System.ComponentModel.DataAnnotations;

namespace Addevent.Requests.Calendars;

/// <summary>
/// The inputs of the RetrieveCalendar operation.
/// </summary>
public sealed record RetrieveCalendarRequest
{
    /// <summary>
    /// Unique identifier for the calendar.
    /// </summary>
    [RegularExpression("^\\S+$")]
    public required string CalendarId { get; init; }
}
