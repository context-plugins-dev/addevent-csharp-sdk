using System.ComponentModel.DataAnnotations;
using Addevent.Models;

namespace Addevent.Requests.Calendars;

/// <summary>
/// The inputs of the UpdateCalendar operation.
/// </summary>
public sealed record UpdateCalendarRequest
{
    /// <summary>
    /// Unique identifier for the calendar.
    /// </summary>
    [RegularExpression("^\\S+$")]
    public required string CalendarId { get; init; }

    public required CalendarInput Body { get; init; }
}
