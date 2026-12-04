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

public record EventInputUpdate
{
    /// <summary>
    /// The event's title. It must be a non-empty, single-line string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    [RegularExpression("^(?!\\s*$).+")]
    public string? Title { get; init; }

    /// <summary>
    /// The ID of the calendar that this event will be associated with. Defaults to the default calendar on the account if not provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("calendar_id")]
    [RegularExpression("^(?!\\s*$).+")]
    public string? CalendarId { get; init; }

    /// <summary>
    /// The start date &amp; time of the event. Accepts datetimes in the following formats:
    /// <list type="bullet">
    ///   <item><description><c>YYYY-MM-DD hh:mm:ss</c> e.g. 2023-11-28 10:00:00</description></item>
    ///   <item><description><c>YYYY-MM-DD hh:mm</c> e.g. 2023-11-28 10:00</description></item>
    ///   <item><description><c>YYYY-MM-DD</c> e.g. 2023-11-28</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datetime_start")]
    [RegularExpression("^\\d{4}-\\d{2}-\\d{2}(\\s\\d{2}:\\d{2}(:\\d{2})?)?$")]
    public string? DatetimeStart { get; init; }

    /// <summary>
    /// The end date &amp; time of the event. Accepts datetimes in the following formats:
    /// <list type="bullet">
    ///   <item><description><c>YYYY-MM-DD hh:mm:ss</c> e.g. 2023-11-28 10:00:00</description></item>
    ///   <item><description><c>YYYY-MM-DD hh:mm</c> e.g. 2023-11-28 10:00</description></item>
    ///   <item><description><c>YYYY-MM-DD</c> e.g. 2023-11-28</description></item>
    /// </list>
    /// <para>
    /// Defaults to <c>datetime_start + 1 hour</c> if not set.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datetime_end")]
    [RegularExpression("^\\d{4}-\\d{2}-\\d{2}(\\s\\d{2}:\\d{2}(:\\d{2})?)?$")]
    public string? DatetimeEnd { get; init; }

    /// <summary>
    /// Whether the event is an all day event. If <c>true</c> then the start and end time of the event are ignored, and only the date is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("all_day_event")]
    public bool? AllDayEvent { get; init; } = false;

    /// <summary>
    /// The event's timezone. This ensures that the event appears at the correct time for users regardless of their timezone.
    /// <para>
    /// The <c>List timezones</c> endpoint returns all of the timezone values that are supported, or you can use our &lt;a href="https://www.addevent.com/c/documentation/tools/time-zone-lookup" target="_blank"&gt;Timezone Lookup Tool&lt;/a&gt; to find a timezone. Defaults to the calendar's timezone if not provided.
    /// </para>
    /// <para>
    /// This property also accepts the value <c>floating</c>, which means that the event will appear at the same time in each user's timezone. For example, the event will be at 2 pm local time for users in Paris and 2 pm for local time for users in San Francisco.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    [RegularExpression("^(?!\\s*$).+")]
    public string? Timezone { get; init; }

    /// <summary>
    /// The event's recurring rule which must use the iCalendar Standard's format. See our &lt;a href="https://www.addevent.com/c/documentation/tools/recurring-rule-generator" target="_blank"&gt;Recurring Rule Generator&lt;/a&gt; for help with generating valid recurring rules.
    /// <para>
    /// Leave this property empty to create an even that does not repeat.
    /// </para>
    /// <para>
    /// <b>Please note:</b>
    /// 1. Recurring rules are advanced functionality and need to be tested before using them.
    /// 2. <c>datetime_start</c> must match the recurring rule to work in strict calendar systems like Outlook (desktop) and Apple Calendar.
    /// 3. Recurring rules are not supported by Yahoo Calendar.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recurring_rule")]
    [RegularExpression("(?:(\\w+)=((?:(?:[^;,=]+,?)*[^;,=])|\"(?:[^\"]|\"\")*\");?)+")]
    public string? RecurringRule { get; init; }

    /// <summary>
    /// The event's description. This field accepts plain text or simplified HTML. Use <c>\n</c> to create a new line. Simplified HTML is not supported by all calendar clients, in which case, the content will be automatically converted into readable text.
    /// <para>
    /// <b>Please note:</b> We recommend keeping your description short and to the point, with a maximum of 500 characters. Some browsers (e.g., Microsoft Edge) limit the number of characters that can be transferred in a URL, so this limit ensures that your event is cross-browser compatible.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// An internal name for the event which will not be displayed publicly. This can be used internally to distinguish between events, to add additional information/context to an event, or to store an external ID that relates to another system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("internal_name")]
    public string? InternalName { get; init; }

    /// <summary>
    /// The event's location. This can be an address or a URL, for example, a meeting or webinar link. Only one of <c>location</c> and <c>location_id</c> can be provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public string? Location { get; init; }

    /// <summary>
    /// The ID of the saved location to associate with the event. The value <c>0</c> means that a saved location is not being used. Only one of <c>location</c> and <c>location_id</c> can be provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location_id")]
    [Minimum(0)]
    public int? LocationId { get; init; }

    /// <summary>
    /// The event organizer's name. If <c>organizer_name</c> is provided, then <c>organizer_email</c> must also be provided. The organizer information is displayed on the event landing page, and including an organizer means the event is considered a <c>meeting</c> by calendar clients such as Outlook (desktop) rather than an <c>appointment</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizer_name")]
    public string? OrganizerName { get; init; }

    /// <summary>
    /// The event organizer's email address. If <c>organizer_email</c> is provided, then <c>organizer_name</c> must also be provided. The organizer information is displayed on the event landing page, and including an organizer means the event is considered a <c>meeting</c> by calendar clients such as Outlook (desktop) rather than an <c>appointment</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizer_email")]
    [RegularExpression("^$|^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$")]
    [Format(FormatKind.Email)]
    public string? OrganizerEmail { get; init; }

    /// <summary>
    /// The number of minutes prior to the start of an event that a reminder notification will be sent to the user via their calendar app. Event reminders are currently only supported by:
    /// * Apple calendar
    /// * Outlook desktop
    /// * Office 365 and Outlook.com (when using the Microsoft Events API)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reminder")]
    [Minimum(0)]
    [Maximum(10800)]
    public int? Reminder { get; init; } = 30;

    /// <summary>
    /// The event's color. This appears in the dashboard and on calendar landing pages or embeddable calendars. Accepts values between <c>1</c> and <c>20</c> that correspond to the colors on the calendar's palette.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("color")]
    [Minimum(1)]
    [Maximum(20)]
    public int? Color { get; init; } = 1;

    /// <summary>
    /// Indicates whether the event appears as *free* or *busy* when the user adds it to their calendar. Accepts the following values:
    /// * <c>free</c>: the event appears as free and does not block the user's calendars
    /// * <c>busy</c>: the event appears as busy and blocks the user's calendar
    /// * <c>default</c>: the event uses the user's default free/busy setting
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("free_busy")]
    public FreeBusy? FreeBusy { get; init; } = FreeBusy.Default;

    /// <summary>
    /// The ID of the custom event landing page template to associate with the event. Accepts the value <c>default</c>, which uses the standard AddEvent template, or the ID of a custom template, which can be retrieved with the <c>List event templates</c> endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("landing_page_template_id")]
    [RegularExpression("^(?!\\s*$).+")]
    public string? LandingPageTemplateId { get; init; } = "default";

    /// <summary>
    /// Whether the event requires a user to respond and enter their information before adding the event to their calendar.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rsvp_enabled")]
    public bool? RsvpEnabled { get; init; } = false;

    /// <summary>
    /// The ID of the custom RSVP form to associate with the event. Accepts the value <c>default</c>, which uses the standard AddEvent template, or the ID of a custom RSVP form, which can be retrieved with the <c>List RSVP forms</c> endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rsvp_form_id")]
    [RegularExpression("^(?!\\s*$).+")]
    public string? RsvpFormId { get; init; } = "default";

    /// <summary>
    /// Arbitary key-value pairs that can be attached to an event. Useful for storing additional structured data on an object, for example, storing external IDs to link an event to another system or linking to custom images for each event. <c>snake_case</c> should be used for custom data keys.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("custom_data")]
    public IReadOnlyDictionary<string, JsonElement>? CustomData
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EventInputUpdate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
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
            && RsvpFormId.ValueEquals(other.RsvpFormId)
            && CustomData.ValueEquals(other.CustomData)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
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
        hash.AddValue(RsvpFormId);
        hash.AddValue(CustomData);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
