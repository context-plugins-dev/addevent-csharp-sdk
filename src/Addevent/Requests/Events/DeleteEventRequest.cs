using System.ComponentModel.DataAnnotations;

namespace Addevent.Requests.Events;

/// <summary>
/// The inputs of the DeleteEvent operation.
/// </summary>
public sealed record DeleteEventRequest
{
    /// <summary>
    /// Unique identifier for the event.
    /// </summary>
    [RegularExpression("^\\S+$")]
    public required string EventId { get; init; }
}
