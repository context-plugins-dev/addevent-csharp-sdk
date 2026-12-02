using System.Text.Json.Serialization;
using Addevent.Core.Models;

namespace Addevent.Models;

/// <summary>
/// Links to additional search results.
/// </summary>
public record Links
{
    /// <summary>
    /// Link to the next page of search results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_page_url")]
    public string? NextPageUrl { get; init; }

    /// <summary>
    /// Link to the previous page of search results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("previous_page_url")]
    public string? PreviousPageUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
