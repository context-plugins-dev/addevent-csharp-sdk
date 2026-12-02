using System.ComponentModel.DataAnnotations;
using Addevent.Models;

namespace Addevent.Requests.RsvpAttendees;

/// <summary>
/// The inputs of the CreateRsvpAttendee operation.
/// </summary>
public sealed record CreateRsvpAttendeeRequest
{
    /// <summary>
    /// Unique identifier for the event.
    /// </summary>
    [RegularExpression("^\\S+$")]
    public required string EventId { get; init; }

    public required AttendeeInput Body { get; init; }
}
