using System.Collections.Generic;
using Addevent.Core.Validation.Attributes;
using Addevent.Models.Enums;

namespace Addevent.Requests.RsvpAttendees;

/// <summary>
/// The inputs of the SearchRsvpAttendees operation.
/// </summary>
public sealed record SearchRsvpAttendeesRequest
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
    /// Only return attendees that RSVP'd with a specific response. Allowed values are <c>going</c>, <c>maybe</c>, <c>not-going</c>.
    /// </summary>
    public IReadOnlyList<AttendingSearchRsvpAttendees>? Attending { get; init; }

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
    /// The RSVP attendee property to sort by. Allowed values are <c>created</c>, <c>email</c>, <c>event_id</c>, or <c>attending</c>. If <c>sort_order</c> is provided, then <c>sort_by</c> must also be provided.
    /// </summary>
    public SortByCalendarAndEventRsvpAttendeesApi SortBy { get; init; } = SortByCalendarAndEventRsvpAttendeesApi.Created;

    /// <summary>
    /// The order of the returned search results, sorted by the property specified in <c>sort_by</c>. Allowed values are <c>asc</c> or <c>desc</c>. If <c>sort_order</c> is provided, then <c>sort_by</c> must also be provided.
    /// </summary>
    public SortOrder SortOrder { get; init; } = SortOrder.Desc;
}
