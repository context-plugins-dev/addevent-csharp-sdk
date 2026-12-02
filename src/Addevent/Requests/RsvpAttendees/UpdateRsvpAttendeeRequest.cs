using System.ComponentModel.DataAnnotations;
using Addevent.Models;

namespace Addevent.Requests.RsvpAttendees;

/// <summary>
/// The inputs of the UpdateRsvpAttendee operation.
/// </summary>
public sealed record UpdateRsvpAttendeeRequest
{
    /// <summary>
    /// Unique identifier for the RSVP attendee.
    /// </summary>
    [RegularExpression("^\\S+$")]
    public required string AttendeeId { get; init; }

    public required AttendeeInput Body { get; init; }
}
