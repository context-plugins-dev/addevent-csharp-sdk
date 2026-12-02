using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Addevent.Core.Validation.Attributes;
using Addevent.Models.Enums;

namespace Addevent.Requests.Events;

/// <summary>
/// The inputs of the SearchEvents operation.
/// </summary>
public sealed record SearchEventsRequest
{
    /// <summary>
    /// Comma-separated list of calendar IDs. Limits search results to those specific calendars.
    /// </summary>
    public IReadOnlyList<string>? CalendarIds { get; init; }

    /// <summary>
    /// Comma-separated list of event IDs. Limits search results to those specific events.
    /// </summary>
    public IReadOnlyList<string>? EventIds { get; init; }

    /// <summary>
    /// Limits search results to events that *end after* this time, i.e. <c>datetime_end &gt;= datetime_min</c>. Timezones are not considered when doing this comparison, it simply compares the naive datetimes. If <c>datetime_min</c> is provided, then the default sorting is changed to <c>datetime_start, asc</c>.
    /// <para>
    /// Accepts datetimes in the following formats:
    /// </para>
    /// <list type="bullet">
    ///   <item><description><c>YYYY-MM-DD hh:mm:ss</c> e.g. 2023-11-28 10:00:00</description></item>
    ///   <item><description><c>YYYY-MM-DD hh:mm</c> e.g. 2023-11-28 10:00</description></item>
    ///   <item><description><c>YYYY-MM-DD</c> e.g. 2023-11-28</description></item>
    /// </list>
    /// </summary>
    [RegularExpression("^\\d{4}-\\d{2}-\\d{2}(\\s\\d{2}:\\d{2}(:\\d{2})?)?$")]
    public string? DatetimeMin { get; init; }

    /// <summary>
    /// Limits search results to events that *start before* this time, i.e. <c>datetime_start =&lt; datetime_max</c>. Timezones are not considered when doing this comparison, it simply compares the naive datetimes. If <c>datetime_max</c> is provided, then the default sorting is changed to <c>datetime_start, asc</c>.
    /// <para>
    /// Accepts datetimes in the following formats:
    /// </para>
    /// <list type="bullet">
    ///   <item><description><c>YYYY-MM-DD hh:mm:ss</c> e.g. 2023-11-28 10:00:00</description></item>
    ///   <item><description><c>YYYY-MM-DD hh:mm</c> e.g. 2023-11-28 10:00</description></item>
    ///   <item><description><c>YYYY-MM-DD</c> e.g. 2023-11-28</description></item>
    /// </list>
    /// </summary>
    [RegularExpression("^\\d{4}-\\d{2}-\\d{2}(\\s\\d{2}:\\d{2}(:\\d{2})?)?$")]
    public string? DatetimeMax { get; init; }

    /// <summary>
    /// Search term that searches across an event's <c>title</c>, <c>internal_name</c>, <c>description</c>, and <c>location</c>. Searches are case-insensitive.
    /// </summary>
    public string? Search { get; init; }

    /// <summary>
    /// Limits search results to objects with a given key-value pair in the <c>custom_data</c> field. If <c>custom_data_key</c> is provided, then <c>custom_data_value</c> must also be provided.
    /// </summary>
    public string? CustomDataKey { get; init; }

    /// <summary>
    /// Limits search results to objects with a given key-value pair in the <c>custom_data</c> field. If <c>custom_data_value</c> is provided, then <c>custom_data_key</c> must also be provided.
    /// </summary>
    public string? CustomDataValue { get; init; }

    /// <summary>
    /// Page number of the search results. The first page of results is <c>page=1</c>.
    /// </summary>
    [Minimum(1)]
    public int Page { get; init; } = 1;

    /// <summary>
    /// A limit on the number of objects to be returned. <c>page_size</c> must be between 1 and 20, and the default is 10.
    /// </summary>
    [Minimum(1)]
    [Maximum(20)]
    public int PageSize { get; init; } = 10;

    /// <summary>
    /// The event property to sort by. Allowed values are <c>created</c>, <c>title</c>, <c>calendar_id</c>, or <c>datetime_start</c>. If <c>sort_order</c> is provided, then <c>sort_by</c> must also be provided. The default sorting is <c>created, desc</c> *unless* <c>datetime_start</c> or <c>datetime_end</c> is provided, in which case the default sorting is <c>datetime_start, asc</c>.
    /// </summary>
    public SortByCalendarAndEventEventsApi SortBy { get; init; } = SortByCalendarAndEventEventsApi.Created;

    /// <summary>
    /// The order of the returned search results, sorted by the property specified in <c>sort_by</c>. Allowed values are <c>asc</c> or <c>desc</c>. If <c>sort_order</c> is provided, then <c>sort_by</c> must also be provided.
    /// </summary>
    public SortOrder SortOrder { get; init; } = SortOrder.Desc;
}
