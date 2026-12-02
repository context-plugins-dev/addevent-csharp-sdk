using System.ComponentModel.DataAnnotations;

namespace Addevent.Requests.Events;

/// <summary>
/// The inputs of the RetrieveEvent operation.
/// </summary>
public sealed record RetrieveEventRequest
{
    /// <summary>
    /// Unique identifier for the event.
    /// </summary>
    [RegularExpression("^\\S+$")]
    public required string EventId { get; init; }
}
