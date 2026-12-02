using System.Text.Json.Serialization;
using Addevent.Core.Models;

namespace Addevent.Models;

public record Calendar
{
    /// <summary>
    /// Unique identifier for the calendar.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// A public identifier for the calendar that is used for sharing the calendar.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unique_key")]
    public string? UniqueKey { get; init; }

    /// <summary>
    /// The calendar's title.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// The default timezone for events on the calendar.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }

    /// <summary>
    /// Day of the week that the calendar begins on. Values are <c>sunday</c> or <c>monday</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("weekday_begin")]
    public string? WeekdayBegin { get; init; }

    /// <summary>
    /// Whether the calendar is the default calendar on the account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_default_calendar")]
    public bool? IsDefaultCalendar { get; init; }

    /// <summary>
    /// The calendar's description. This appears on the calendar landing page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// An internal name for the calendar. This will not be displayed publicly.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("internal_name")]
    public string? InternalName { get; init; }

    /// <summary>
    /// The color of the calendar which appears in the dashboard. Values are between <c>1</c> and <c>20</c> and correspond to the colors on the calendar's palette.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("calendar_color")]
    public int? CalendarColor { get; init; }

    /// <summary>
    /// The ID of the custom color palette that is associated with the calendar. The value <c>default</c> indicates that the standard AddEvent palette is being used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("palette_id")]
    public string? PaletteId { get; init; }

    /// <summary>
    /// The ID of the custom calendar landing page template that is associated with the calendar. The value <c>default</c> indicates that the standard AddEvent template is being used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("landing_page_template_id")]
    public string? LandingPageTemplateId { get; init; }

    /// <summary>
    /// The ID of the custom embeddable calendar template that is associated with the calendar. The value <c>default</c> indicates that the standard AddEvent template is being used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("embeddable_calendar_template_id")]
    public string? EmbeddableCalendarTemplateId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stats")]
    public CalendarStats? Stats { get; init; }

    /// <summary>
    /// Arbitary key-value pairs that can be attached to a calendar. Useful for storing additional structured data on an object, for example, storing external IDs to link a calendar to another system or linking to custom images for each calendar.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("custom_data")]
    public object? CustomData { get; init; }

    /// <summary>
    /// The public URL to the calendar landing page. Used for sharing the calendar.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("link_long")]
    public string? LinkLong { get; init; }

    /// <summary>
    /// The public short URL to the calendar landing page. Used for sharing the calendar.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("link_short")]
    public string? LinkShort { get; init; }

    /// <summary>
    /// Time at which the calendar was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created")]
    public string? Created { get; init; }

    /// <summary>
    /// Time at which the calendar was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modified")]
    public string? Modified { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
