using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Addevent.Core.Extensions;
using Addevent.Core.Models;
using Addevent.Core.Validation;
using Addevent.Core.Validation.Attributes;
using Addevent.Models.Enums;

namespace Addevent.Models;

public record AttendeeInput
{
    /// <summary>
    /// Email address of the RSVP attendee. Update and reminder emails about the event will be sent to this email address. Email addresses must be unique for each attendee of a given event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    [RegularExpression("^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$")]
    [Format(FormatKind.Email)]
    public string? Email { get; init; }

    /// <summary>
    /// The attendee's response to the event. The following responses are allowed: <c>going</c>, <c>maybe</c>, <c>not-going</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attending")]
    public Attending? Attending { get; init; } = Attending.Going;

    /// <summary>
    /// By default, no attendee confirmation or organizer notification emails are sent when a new RSVP attendee is created via the API. If this parameter is set to <c>active</c> then when a new RSVP attendee is created via the API:
    /// <list type="bullet">
    ///   <item><description>an attendee confirmation email is sent to the RSVP attendee's email address if confirmation emails are enabled for the event</description></item>
    ///   <item><description>an internal organizer notification email is sent to to the organizer notification email addresses listed under RSVP settings(<c>notify_emails</c>) if <c>notify_frequency</c> is set to <c>all</c> for an event.</description></item>
    /// </list>
    /// <para>
    /// Note that attendee reminder and follow-up emails are not affected by this setting.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notify")]
    public Notify? Notify { get; init; }

    /// <summary>
    /// The default RSVP form has one required input field (<c>name</c>: the user's name). <b>You must provide a value for this field when making the request.</b>
    /// <para>
    /// Create a custom RSVP forms to collect additional information about your RSVP attendees - https://dashboard.addevent.com/forms/rsvp
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rsvp_form_data")]
    public IReadOnlyDictionary<string, JsonElement>? RsvpFormData
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttendeeInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Email.ValueEquals(other.Email)
            && Attending.ValueEquals(other.Attending)
            && Notify.ValueEquals(other.Notify)
            && RsvpFormData.ValueEquals(other.RsvpFormData)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Email);
        hash.AddValue(Attending);
        hash.AddValue(Notify);
        hash.AddValue(RsvpFormData);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
