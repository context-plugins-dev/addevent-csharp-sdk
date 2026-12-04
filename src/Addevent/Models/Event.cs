using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Addevent.Core.Extensions;
using Addevent.Core.Models;
using Addevent.Core.Validation;
using Addevent.Core.Validation.Attributes;

namespace Addevent.Models;

public record Event
{
    /// <summary>
    /// Unique identifier for the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Public identifier for the event that is used for sharing the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unique_key")]
    public string? UniqueKey { get; init; }

    /// <summary>
    /// The event's title.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// The ID of the calendar that the event is associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("calendar_id")]
    public string? CalendarId { get; init; }

    /// <summary>
    /// The start date &amp; time of the event. Datetimes are in <c>YYYY-MM-DD hh:mm:ss</c> format e.g. 2023-11-28 10:00:00
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datetime_start")]
    public string? DatetimeStart { get; init; }

    /// <summary>
    /// The end date &amp; time of the event. Datetimes are in <c>YYYY-MM-DD hh:mm:ss</c> format e.g. 2023-11-28 10:00:00
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datetime_end")]
    public string? DatetimeEnd { get; init; }

    /// <summary>
    /// Whether the event is an all day event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("all_day_event")]
    public bool? AllDayEvent { get; init; }

    /// <summary>
    /// The event's timezone. The value <c>floating</c> means that the event will appear at the same time in each user's timezone. For example, the event will be at 2 pm local time for users in Paris and 2 pm local time for users in San Francisco.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }

    /// <summary>
    /// The event's recurring rule in the iCalendar Standard's format. If this value is empty, then the event does not repeat.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recurring_rule")]
    public string? RecurringRule { get; init; }

    /// <summary>
    /// The event's description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// An internal name for the event. This will not be displayed publicly.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("internal_name")]
    public string? InternalName { get; init; }

    /// <summary>
    /// The location of the event. This can be an address or a URL, for example, a meeting or webinar link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public string? Location { get; init; }

    /// <summary>
    /// The ID of a saved location that is associated with the event. The value <c>0</c> indicates that a saved location is not being used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location_id")]
    public int? LocationId { get; init; }

    /// <summary>
    /// The event organizer's name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizer_name")]
    public string? OrganizerName { get; init; }

    /// <summary>
    /// The event organizer's email.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizer_email")]
    [Format(FormatKind.Email)]
    public string? OrganizerEmail { get; init; }

    /// <summary>
    /// The number of minutes prior to the start of an event that a reminder notification will be sent to the user via their calendar app. Event reminders are currently only supported by:
    /// * Apple Calendar
    /// * Outlook desktop
    /// * Office 365 and Outlook.com (when using the Microsoft Events API)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reminder")]
    public int? Reminder { get; init; }

    /// <summary>
    /// The event's color. This appears in the dashboard and on calendar landing pages or embeddable calendars. Values are between <c>1</c> and <c>20</c> and correspond to the colors on the calendar's palette.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("color")]
    public int? Color { get; init; }

    /// <summary>
    /// Indicates whether the event appears as *free* or *busy* in the user's calendar. Values are <c>free</c>, <c>busy</c>, or <c>default</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("free_busy")]
    public string? FreeBusy { get; init; }

    /// <summary>
    /// The ID of the custom event landing page template that is associated with the event. The value <c>default</c> indicates that the standard AddEvent template is being used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("landing_page_template_id")]
    public string? LandingPageTemplateId { get; init; }

    /// <summary>
    /// Whether the event requires a user to respond and enter their information before adding the event to their calendar.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rsvp_enabled")]
    public bool? RsvpEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rsvp")]
    public Rsvp? Rsvp { get; init; }

    /// <summary>
    /// Arbitary key-value pairs that can be attached to an event. Useful for storing additional structured data on an object, for example, storing external IDs to link an event to another system or linking to custom images for each event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("custom_data")]
    public IReadOnlyDictionary<string, JsonElement>? CustomData
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The public URL to the event landing page. Used for sharing the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("link_long")]
    public string? LinkLong { get; init; }

    /// <summary>
    /// The public short URL to the event landing page. Used for sharing the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("link_short")]
    public string? LinkShort { get; init; }

    /// <summary>
    /// Time at which the event was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created")]
    public string? Created { get; init; }

    /// <summary>
    /// Time at which the event was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modified")]
    public string? Modified { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Event? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && UniqueKey.ValueEquals(other.UniqueKey)
            && Title.ValueEquals(other.Title)
            && CalendarId.ValueEquals(other.CalendarId)
            && DatetimeStart.ValueEquals(other.DatetimeStart)
            && DatetimeEnd.ValueEquals(other.DatetimeEnd)
            && AllDayEvent.ValueEquals(other.AllDayEvent)
            && Timezone.ValueEquals(other.Timezone)
            && RecurringRule.ValueEquals(other.RecurringRule)
            && Description.ValueEquals(other.Description)
            && InternalName.ValueEquals(other.InternalName)
            && Location.ValueEquals(other.Location)
            && LocationId.ValueEquals(other.LocationId)
            && OrganizerName.ValueEquals(other.OrganizerName)
            && OrganizerEmail.ValueEquals(other.OrganizerEmail)
            && Reminder.ValueEquals(other.Reminder)
            && Color.ValueEquals(other.Color)
            && FreeBusy.ValueEquals(other.FreeBusy)
            && LandingPageTemplateId.ValueEquals(other.LandingPageTemplateId)
            && RsvpEnabled.ValueEquals(other.RsvpEnabled)
            && Rsvp.ValueEquals(other.Rsvp)
            && CustomData.ValueEquals(other.CustomData)
            && LinkLong.ValueEquals(other.LinkLong)
            && LinkShort.ValueEquals(other.LinkShort)
            && Created.ValueEquals(other.Created)
            && Modified.ValueEquals(other.Modified)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(UniqueKey);
        hash.AddValue(Title);
        hash.AddValue(CalendarId);
        hash.AddValue(DatetimeStart);
        hash.AddValue(DatetimeEnd);
        hash.AddValue(AllDayEvent);
        hash.AddValue(Timezone);
        hash.AddValue(RecurringRule);
        hash.AddValue(Description);
        hash.AddValue(InternalName);
        hash.AddValue(Location);
        hash.AddValue(LocationId);
        hash.AddValue(OrganizerName);
        hash.AddValue(OrganizerEmail);
        hash.AddValue(Reminder);
        hash.AddValue(Color);
        hash.AddValue(FreeBusy);
        hash.AddValue(LandingPageTemplateId);
        hash.AddValue(RsvpEnabled);
        hash.AddValue(Rsvp);
        hash.AddValue(CustomData);
        hash.AddValue(LinkLong);
        hash.AddValue(LinkShort);
        hash.AddValue(Created);
        hash.AddValue(Modified);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
