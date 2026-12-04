using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Addevent.Core;
using Addevent.Core.Exceptions;
using Addevent.Core.Models;
using Addevent.Core.Request;
using Addevent.Core.Response;
using Addevent.Errors;
using Addevent.Models;
using Addevent.Requests.Calendars;

namespace Addevent.Api;

public sealed class Calendars
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Calendars(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a calendar
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Calendar"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCalendarError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new calendar.
    /// </remarks>
    public Task<Calendar> CreateCalendar(CreateCalendarRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/calendars"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Calendar>(),
            CreateCalendarError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a calendar
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCalendarError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Permenantly deletes a calendar. It cannot be undone.
    /// </remarks>
    public Task DeleteCalendar(DeleteCalendarRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/calendars/{calendar_id}"),
            [new TemplateParam("calendar_id", request.CalendarId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteCalendarError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a calendar
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Calendar"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveCalendarError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a calendar object.
    /// </remarks>
    public Task<Calendar> RetrieveCalendar(RetrieveCalendarRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/calendars/{calendar_id}"),
            [new TemplateParam("calendar_id", request.CalendarId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Calendar>(),
            RetrieveCalendarError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search calendars
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CalendarSearch200"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchCalendarsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Search for calendars you've previously created. Returns a search result object that contains a <c>calendar</c> property that contains an array of up to <c>page_size</c> calendars. If no calendars match the query, the resulting array will be empty.
    /// </remarks>
    public Task<CalendarSearch200> SearchCalendars(SearchCalendarsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/calendars"),
            [],
            [
                new Param("calendar_ids", request.CalendarIds, SerializationFormat.Csv),
                new Param("page", request.Page),
                new Param("page_size", request.PageSize),
                new Param("sort_by", request.SortBy),
                new Param("sort_order", request.SortOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CalendarSearch200>(),
            SearchCalendarsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a calendar
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Calendar"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCalendarError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a calendar by setting the values of the parameters passed. Any parameters not provided will be left unchanged. This request accepts mostly the same properties as the calendar creation call.
    /// </remarks>
    public Task<Calendar> UpdateCalendar(UpdateCalendarRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/calendars/{calendar_id}"),
            [new TemplateParam("calendar_id", request.CalendarId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Calendar>(),
            UpdateCalendarError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
