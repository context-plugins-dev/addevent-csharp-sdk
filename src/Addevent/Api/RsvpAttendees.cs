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
using Addevent.Requests.RsvpAttendees;

namespace Addevent.Api;

public sealed class RsvpAttendees
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal RsvpAttendees(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create an RSVP attendee
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Attendee"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRsvpAttendeeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new RSVP attendee on an existing event.
    /// </remarks>
    public Task<Attendee> CreateRsvpAttendee(CreateRsvpAttendeeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/events/{event_id}/rsvps"),
            [new TemplateParam("event_id", request.EventId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Attendee>(),
            CreateRsvpAttendeeError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete an RSVP attendee
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteRsvpAttendeeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Permenantly deletes an RSVP attendee. It cannot be undone.
    /// </remarks>
    public Task DeleteRsvpAttendee(DeleteRsvpAttendeeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/rsvps/{attendee_id}"),
            [new TemplateParam("attendee_id", request.AttendeeId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteRsvpAttendeeError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve an RSVP attendee
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Attendee"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveRsvpAttendeeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves an RSVP attendee object.
    /// </remarks>
    public Task<Attendee> RetrieveRsvpAttendee(RetrieveRsvpAttendeeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/rsvps/{attendee_id}"),
            [new TemplateParam("attendee_id", request.AttendeeId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Attendee>(),
            RetrieveRsvpAttendeeError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search RSVP attendees
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AttendeeSearch200"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchRsvpAttendeesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Search for RSVP attendees that have been previously created. Returns a search result object that contains an <c>rsvps</c> property that contains an array of up to <c>page_size</c> RSVP attendees. If no RSVP attendees match the query, the resulting array will be empty.
    /// </remarks>
    public Task<AttendeeSearch200> SearchRsvpAttendees(SearchRsvpAttendeesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/rsvps"),
            [],
            [
                new Param("calendar_ids", request.CalendarIds, SerializationFormat.Csv),
                new Param("event_ids", request.EventIds, SerializationFormat.Csv),
                new Param("attending", request.Attending),
                new Param("page", request.Page),
                new Param("page_size", request.PageSize),
                new Param("sort_by", request.SortBy),
                new Param("sort_order", request.SortOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AttendeeSearch200>(),
            SearchRsvpAttendeesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an RSVP attendee
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Attendee"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRsvpAttendeeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an RSVP attendee by setting the values of the parameters passed. Any parameters not provided will be left unchanged. This request accepts mostly the same properties as the RSVP attendee creation call.
    /// </remarks>
    public Task<Attendee> UpdateRsvpAttendee(UpdateRsvpAttendeeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/rsvps/{attendee_id}"),
            [new TemplateParam("attendee_id", request.AttendeeId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Attendee>(),
            UpdateRsvpAttendeeError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
