using System.Text.Json.Serialization;
using Addevent.Core.Models;

namespace Addevent.Models;

/// <summary>
/// The event's RSVP stats.
/// </summary>
public record EventRsvpStats
{
    /// <summary>
    /// The number of seats left for the event. Calculated as <c>seats_limit - count_going</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seats_left")]
    public int? SeatsLeft { get; init; }

    /// <summary>
    /// The total number of RSVP attendees who have responded to an event, regardless of their response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count_total")]
    public int? CountTotal { get; init; }

    /// <summary>
    /// The number of RSVP attendees who have responded <c>going</c> to an event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count_going")]
    public int? CountGoing { get; init; }

    /// <summary>
    /// The number of RSVP attendees who have responded <c>maybe</c> to an event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count_maybe")]
    public int? CountMaybe { get; init; }

    /// <summary>
    /// The number of RSVP attendees who have responded <c>not-going</c> to an event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count_cantgo")]
    public int? CountCantgo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
