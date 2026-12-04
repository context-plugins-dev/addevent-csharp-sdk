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
using Addevent.Requests.CalendarSubscribers;

namespace Addevent.Api;

public sealed class CalendarSubscribers
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CalendarSubscribers(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete a calendar subscriber
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCalendarSubscriberError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Permenantly deletes a calendar subscriber. It cannot be undone.
    /// </remarks>
    public Task DeleteCalendarSubscriber(DeleteCalendarSubscriberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/subscribers/{subscriber_id}"),
            [new TemplateParam("subscriber_id", request.SubscriberId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteCalendarSubscriberError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a calendar subscriber
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Subscriber"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveCalendarSubscriberError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a calendar subscriber object.
    /// </remarks>
    public Task<Subscriber> RetrieveCalendarSubscriber(RetrieveCalendarSubscriberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/subscribers/{subscriber_id}"),
            [new TemplateParam("subscriber_id", request.SubscriberId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Subscriber>(),
            RetrieveCalendarSubscriberError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search calendar subscribers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SubscriberSearch200"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchCalendarSubscribersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Search for calendar subscribers that have been previously created. Returns a search result object that contains a <c>subscribers</c> property that contains an array of up to <c>page_size</c> calendar subscribers. If no calendar subscribers match the query, the resulting array will be empty.
    /// </remarks>
    public Task<SubscriberSearch200> SearchCalendarSubscribers(SearchCalendarSubscribersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/subscribers"),
            [],
            [
                new Param("calendar_ids", request.CalendarIds, SerializationFormat.Csv),
                new Param("status", request.Status),
                new Param("page", request.Page),
                new Param("page_size", request.PageSize),
                new Param("sort_by", request.SortBy),
                new Param("sort_order", request.SortOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SubscriberSearch200>(),
            SearchCalendarSubscribersError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
