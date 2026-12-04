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
using Addevent.Requests.Events;

namespace Addevent.Api;

public sealed class Events
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Events(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create an event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Event"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new event on an existing calendar.
    /// </remarks>
    public Task<Event> CreateEvent(CreateEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/events"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Event>(),
            CreateEventError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete an event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Permenantly deletes an event. It cannot be undone.
    /// </remarks>
    public Task DeleteEvent(DeleteEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/events/{event_id}"),
            [new TemplateParam("event_id", request.EventId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteEventError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve an event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Event"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves an event object.
    /// </remarks>
    public Task<Event> RetrieveEvent(RetrieveEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/events/{event_id}"),
            [new TemplateParam("event_id", request.EventId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Event>(),
            RetrieveEventError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EventSearch200"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchEventsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Search for events you've previously created. Returns a search result object that contains an <c>events</c> property that contains an array of up to <c>page_size</c> events. If no events match the query, the resulting array will be empty.
    /// </remarks>
    public Task<EventSearch200> SearchEvents(SearchEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/events"),
            [],
            [
                new Param("calendar_ids", request.CalendarIds, SerializationFormat.Csv),
                new Param("event_ids", request.EventIds, SerializationFormat.Csv),
                new Param("datetime_min", request.DatetimeMin),
                new Param("datetime_max", request.DatetimeMax),
                new Param("search", request.Search),
                new Param("custom_data_key", request.CustomDataKey),
                new Param("custom_data_value", request.CustomDataValue),
                new Param("page", request.Page),
                new Param("page_size", request.PageSize),
                new Param("sort_by", request.SortBy),
                new Param("sort_order", request.SortOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EventSearch200>(),
            SearchEventsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Event"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an event by setting the values of the parameters passed. Any parameters not provided will be left unchanged. This request accepts mostly the same properties as the event creation call.
    /// </remarks>
    public Task<Event> UpdateEvent(UpdateEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/events/{event_id}"),
            [new TemplateParam("event_id", request.EventId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Event>(),
            UpdateEventError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
