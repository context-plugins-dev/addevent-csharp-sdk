using System.ComponentModel.DataAnnotations;

namespace Addevent.Requests.RsvpAttendees;

/// <summary>
/// The inputs of the DeleteRsvpAttendee operation.
/// </summary>
public sealed record DeleteRsvpAttendeeRequest
{
    /// <summary>
    /// Unique identifier for the RSVP attendee.
    /// </summary>
    [RegularExpression("^\\S+$")]
    public required string AttendeeId { get; init; }
}
