using System.ComponentModel.DataAnnotations;
using Addevent.Models;

namespace Addevent.Requests.Events;

/// <summary>
/// The inputs of the UpdateEvent operation.
/// </summary>
public sealed record UpdateEventRequest
{
    /// <summary>
    /// Unique identifier for the event.
    /// </summary>
    [RegularExpression("^\\S+$")]
    public required string EventId { get; init; }

    public required EventInputUpdate Body { get; init; }
}
