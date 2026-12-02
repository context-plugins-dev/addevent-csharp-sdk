using System.Collections.Generic;
using System.Text.Json.Serialization;
using Addevent.Core.Models;

namespace Addevent.Models;

public record AttendeeSearch200
{
    /// <summary>
    /// Meta data about the search results and paging.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pagination")]
    public PaginationModel? Pagination { get; init; }

    /// <summary>
    /// Links to additional search results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public Links? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rsvps")]
    public IReadOnlyList<Attendee>? Rsvps { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
