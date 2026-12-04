using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Addevent.Core.Extensions;
using Addevent.Core.Models;
using Addevent.Core.Validation;
using Addevent.Core.Validation.Attributes;

namespace Addevent.Models;

public record Attendee
{
    /// <summary>
    /// Unique identifier of the RSVP attendee.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The ID of the event associated with the RSVP attendee.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("event_id")]
    public string? EventId { get; init; }

    /// <summary>
    /// Email address of the attendee. Update and reminder emails about the event will be sent to this email address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    [Format(FormatKind.Email)]
    public string? Email { get; init; }

    /// <summary>
    /// The attendee's response to the event. Attendee response is one of the following values: <c>going</c>, <c>maybe</c>, <c>not-going</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attending")]
    public string? Attending { get; init; }

    /// <summary>
    /// Values entered by the user in the RSVP form when responding to the event. The default RSVP form contains a single input field to collect the user's name (<c>name</c>). Other data can be collected using a custom RSVP form.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rsvp_form_data")]
    public IReadOnlyDictionary<string, JsonElement>? RsvpFormData
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The names of the input fields for the RSVP form. The names of these input fields can be matched to the values entered by the attendee using the keys of both objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rsvp_form_labels")]
    public IReadOnlyDictionary<string, JsonElement>? RsvpFormLabels
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The user's location where they subscribed to a calendar or RSVPd to an event. Note that for users that are located in regions covered by GDPR, this data is automatically annonymized. You can also choose to annonymize all geolcation data collection for your account from your settings page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geo_location")]
    public Geolocation? GeoLocation { get; init; }

    /// <summary>
    /// Time at which the attendee was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created")]
    public string? Created { get; init; }

    /// <summary>
    /// Time at which the attendee was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modified")]
    public string? Modified { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Attendee? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && EventId.ValueEquals(other.EventId)
            && Email.ValueEquals(other.Email)
            && Attending.ValueEquals(other.Attending)
            && RsvpFormData.ValueEquals(other.RsvpFormData)
            && RsvpFormLabels.ValueEquals(other.RsvpFormLabels)
            && GeoLocation.ValueEquals(other.GeoLocation)
            && Created.ValueEquals(other.Created)
            && Modified.ValueEquals(other.Modified)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(EventId);
        hash.AddValue(Email);
        hash.AddValue(Attending);
        hash.AddValue(RsvpFormData);
        hash.AddValue(RsvpFormLabels);
        hash.AddValue(GeoLocation);
        hash.AddValue(Created);
        hash.AddValue(Modified);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
