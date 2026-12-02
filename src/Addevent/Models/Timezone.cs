using System.Text.Json.Serialization;
using Addevent.Core.Models;

namespace Addevent.Models;

public record Timezone
{
    /// <summary>
    /// The timezone's name. This is the value that should be used in the <c>timezone</c> property when creating/updating an event or a calendar.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The local time in the timezone when the response is generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("local_time")]
    public string? LocalTime { get; init; }

    /// <summary>
    /// Whether or not the timezone is currently observing daylight savings time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_dst")]
    public bool? IsDst { get; init; }

    /// <summary>
    /// The difference in minutes between UTC (formerly GMT) and the timezone. Shows <c>-</c> to indicate a negative difference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("utc_offset")]
    public int? UtcOffset { get; init; }

    /// <summary>
    /// The difference in hours between UTC (formerly GMT) and the timezone. Shows <c>-</c> or <c>+</c> to indicate a positive or negative difference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("utc_offset_hours")]
    public string? UtcOffsetHours { get; init; }

    /// <summary>
    /// Abbreviation for the timezone. This is typically the three letter acronym that is used when displaying the timezone e.g. <c>PST</c>, <c>CET</c>. This value should not be used in the timezone property when creating/updating an event or calendar.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tzid_abbr")]
    public string? TzidAbbr { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
