using System.ComponentModel.DataAnnotations;

namespace Addevent.Requests.CalendarSubscribers;

/// <summary>
/// The inputs of the RetrieveCalendarSubscriber operation.
/// </summary>
public sealed record RetrieveCalendarSubscriberRequest
{
    /// <summary>
    /// Unique identifier for the calendar subscriber.
    /// </summary>
    [RegularExpression("^\\S+$")]
    public required string SubscriberId { get; init; }
}
