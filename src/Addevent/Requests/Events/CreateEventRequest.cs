using Addevent.Models;

namespace Addevent.Requests.Events;

/// <summary>
/// The inputs of the CreateEvent operation.
/// </summary>
public sealed record CreateEventRequest
{
    public required EventInput Body { get; init; }
}
