using System.ComponentModel.DataAnnotations;

namespace Addevent.Requests.RsvpAttendees;

/// <summary>
/// The inputs of the RetrieveRsvpAttendee operation.
/// </summary>
public sealed record RetrieveRsvpAttendeeRequest
{
    /// <summary>
    /// Unique identifier for the RSVP attendee.
    /// </summary>
    [RegularExpression("^\\S+$")]
    public required string AttendeeId { get; init; }
}
