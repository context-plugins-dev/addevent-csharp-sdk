using System.Text.Json.Serialization;
using Addevent.Core.Models;

namespace Addevent.Models;

/// <summary>
/// Meta data about the search results and paging.
/// </summary>
public record PaginationModel
{
    /// <summary>
    /// Page number of the current page of search results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("current_page")]
    public int? CurrentPage { get; init; }

    /// <summary>
    /// Page number of the next page of search results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_page")]
    public int? NextPage { get; init; }

    /// <summary>
    /// Page number of the previous page of search results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("previous_page")]
    public int? PreviousPage { get; init; }

    /// <summary>
    /// The total number of objects in the search results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_items")]
    public int? TotalItems { get; init; }

    /// <summary>
    /// The total number of pages of search results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_pages")]
    public int? TotalPages { get; init; }

    /// <summary>
    /// The number of search results per page
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("page_size")]
    public int? PageSize { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
