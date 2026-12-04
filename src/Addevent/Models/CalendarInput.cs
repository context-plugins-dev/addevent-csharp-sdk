using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Addevent.Core.Extensions;
using Addevent.Core.Models;
using Addevent.Core.Validation.Attributes;
using Addevent.Models.Enums;

namespace Addevent.Models;

public record CalendarInput
{
    /// <summary>
    /// The calendar's title. It must be a non-empty, single-line string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    [RegularExpression("^(?!\\s*$).+")]
    public string? Title { get; init; }

    /// <summary>
    /// The default timezone for events created on this calendar. The <c>List timezones</c> endpoint returns all of the timezone values that are supported, or you can use our &lt;a href="https://www.addevent.com/c/documentation/tools/time-zone-lookup" target="_blank"&gt;Timezone Lookup Tool&lt;/a&gt; to find a timezone. Defaults to <c>America/Los_Angeles</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    [RegularExpression("^(?!\\s*$).+")]
    public string? Timezone { get; init; } = "America/Los_Angeles";

    /// <summary>
    /// The day of the week that the calendar starts on. Values are <c>sunday</c> or <c>monday</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("weekday_begin")]
    public WeekdayBegin? WeekdayBegin { get; init; } = WeekdayBegin.Sunday;

    /// <summary>
    /// The calendar's description. This appears on the calendar landing page and can be used to display additional information to users about the calendar. Accepts plain text and simplified HTML.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// An internal name for the calendar which will not be displayed publicly. This can be used internally to distinguish between calendars, to add additional information/context to a calendar, or to store an external ID that relates to another system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("internal_name")]
    public string? InternalName { get; init; }

    /// <summary>
    /// The color of the calendar. This appears in the dashboard. Accepts values between <c>1</c> and <c>20</c> that correspond to the colors on the calendar's palette.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("calendar_color")]
    [Minimum(1)]
    [Maximum(20)]
    public int? CalendarColor { get; init; } = 1;

    /// <summary>
    /// The ID of the custom calendar landing page template to associate with the calendar. Accepts the value <c>default</c>, which uses the standard AddEvent template, or the ID of a custom template, which can be retrieved with the <c>List calendar templates</c> endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("landing_page_template_id")]
    [RegularExpression("^(?!\\s*$).+")]
    public string? LandingPageTemplateId { get; init; } = "default";

    /// <summary>
    /// The ID of the custom embeddable calendar template to associate with the calendar. Accepts the value <c>default</c>, which uses the standard AddEvent template, or the ID of a custom template, which can be retrieved with the <c>List calendar templates</c> endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("embeddable_calendar_template_id")]
    [RegularExpression("^(?!\\s*$).+")]
    public string? EmbeddableCalendarTemplateId { get; init; } = "default";

    /// <summary>
    /// Arbitary key-value pairs that can be attached to a calendar. Useful for storing additional structured data on an object, for example, storing external IDs to link a calendar to another system or linking to custom images for each calendar.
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

    public virtual bool Equals(CalendarInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Timezone.ValueEquals(other.Timezone)
            && WeekdayBegin.ValueEquals(other.WeekdayBegin)
            && Description.ValueEquals(other.Description)
            && InternalName.ValueEquals(other.InternalName)
            && CalendarColor.ValueEquals(other.CalendarColor)
            && LandingPageTemplateId.ValueEquals(other.LandingPageTemplateId)
            && EmbeddableCalendarTemplateId.ValueEquals(other.EmbeddableCalendarTemplateId)
            && CustomData.ValueEquals(other.CustomData)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Timezone);
        hash.AddValue(WeekdayBegin);
        hash.AddValue(Description);
        hash.AddValue(InternalName);
        hash.AddValue(CalendarColor);
        hash.AddValue(LandingPageTemplateId);
        hash.AddValue(EmbeddableCalendarTemplateId);
        hash.AddValue(CustomData);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
