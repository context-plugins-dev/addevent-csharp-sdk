using System.Text.Json.Serialization;
using Addevent.Core.Models;

namespace Addevent.Models;

public record Rsvp
{
    /// <summary>
    /// The event's RSVP settings. These settings only apply if <c>rsvp_enabled</c> is set to <c>true</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("settings")]
    public EventRsvpSettings? Settings { get; init; }

    /// <summary>
    /// The event's RSVP stats.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stats")]
    public EventRsvpStats? Stats { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
