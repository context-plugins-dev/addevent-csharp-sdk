using System.ComponentModel.DataAnnotations;

namespace Addevent.Requests.Calendars;

/// <summary>
/// The inputs of the DeleteCalendar operation.
/// </summary>
public sealed record DeleteCalendarRequest
{
    /// <summary>
    /// Unique identifier for the calendar.
    /// </summary>
    [RegularExpression("^\\S+$")]
    public required string CalendarId { get; init; }
}
