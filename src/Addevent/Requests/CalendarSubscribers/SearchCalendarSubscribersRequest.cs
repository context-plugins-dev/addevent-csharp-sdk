using System.Collections.Generic;
using Addevent.Core.Validation.Attributes;
using Addevent.Models.Enums;

namespace Addevent.Requests.CalendarSubscribers;

/// <summary>
/// The inputs of the SearchCalendarSubscribers operation.
/// </summary>
public sealed record SearchCalendarSubscribersRequest
{
    /// <summary>
    /// Comma-separated list of calendar IDs. Limits search results to those specific calendars.
    /// </summary>
    public IReadOnlyList<string>? CalendarIds { get; init; }

    /// <summary>
    /// Only return subscribers with a specific status. Allowed values are:
    /// <list type="bullet">
    ///   <item><description><c>active</c>: The calendar subscriber's feed has synced in the last 30 days.</description></item>
    ///   <item><description><c>inactive</c>: The calendar subscriber's feed has not synced in the last 30 days.</description></item>
    ///   <item><description><c>blocked</c>: The calendar subscriber has been blocked by the calendar owner. The calendar subscriber's feed will not show any events.</description></item>
    /// </list>
    /// </summary>
    public IReadOnlyList<Status>? Status { get; init; }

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
    /// The calendar subscriber property to sort by. Allowed values are <c>created</c>, <c>synced</c>, or <c>calendar_id</c>. If <c>sort_order</c> is provided, then <c>sort_by</c> must also be provided.
    /// </summary>
    public SortBy SortBy { get; init; } = SortBy.Created;

    /// <summary>
    /// The order of the returned search results, sorted by the property specified in <c>sort_by</c>. Allowed values are <c>asc</c> or <c>desc</c>. If <c>sort_order</c> is provided, then <c>sort_by</c> must also be provided.
    /// </summary>
    public SortOrder SortOrder { get; init; } = SortOrder.Desc;
}
