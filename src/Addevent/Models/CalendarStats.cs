using System.Text.Json.Serialization;
using Addevent.Core.Models;

namespace Addevent.Models;

public record CalendarStats
{
    /// <summary>
    /// The number of active subscribers on the calendar. An active subscriber means that the calendar feed has synced within the last 30 days.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscriber_active_count")]
    public int? SubscriberActiveCount { get; init; }

    /// <summary>
    /// The total number of subscribers on the calendar. This includes all active subscribers, as well as inactive subscribers (which means that the calendar feed has not synced within the last 30 days), and calendar subscribers who were manually blocked by the calendar owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscribers_all_count")]
    public int? SubscribersAllCount { get; init; }

    /// <summary>
    /// The total number of events on the calendar.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("events_count")]
    public int? EventsCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
