using System.Text.Json.Serialization;
using Addevent.Core.Models;

namespace Addevent.Models;

/// <summary>
/// The event's RSVP settings. These settings only apply if <c>rsvp_enabled</c> is set to <c>true</c>.
/// </summary>
public record EventRsvpSettings
{
    /// <summary>
    /// The ID of the custom event landing page template that is associated with the event. The value <c>default</c> indicates that the standard AddEvent template is being used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rsvp_form_id")]
    public string? RsvpFormId { get; init; }

    /// <summary>
    /// Whether the number of seats for an event is limited. If <c>true</c>, then a limit of <c>seats_limit</c> responses applies to the event. If <c>false</c> there is no limit to the number of responses that will be accepted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seats_limited")]
    public bool? SeatsLimited { get; init; }

    /// <summary>
    /// The number of seats that the event is limited to. Once this limit is reached, no additional responses will be accepted for the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seats_limit")]
    public int? SeatsLimit { get; init; }

    /// <summary>
    /// Whether the event is still accepting RSVP responses. If <c>true</c>, then no additional responses will be accepted for the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inactive")]
    public bool? Inactive { get; init; }

    /// <summary>
    /// A comma-separated list of email addresses that will be sent internal notification emails based on the <c>notify_frequency</c> setting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notify_emails")]
    public string? NotifyEmails { get; init; }

    /// <summary>
    /// Indicates how often internal notification emails should be sent for new RSVP attendees:
    /// <list type="bullet">
    ///   <item><description><c>none</c>: don't send any notification emails</description></item>
    ///   <item><description><c>all</c>: send a notification email for each new RSVP attendee</description></item>
    ///   <item><description><c>summary</c>: send a daily summary email with a list of the new RSVP attendees from that day</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notify_frequency")]
    public string? NotifyFrequency { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
