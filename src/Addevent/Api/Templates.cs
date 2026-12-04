using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Addevent.Core;
using Addevent.Core.ErrorResponse;
using Addevent.Core.Exceptions;
using Addevent.Core.Models;
using Addevent.Core.Request;
using Addevent.Core.Response;
using Addevent.Errors;
using Addevent.Models;
using Addevent.Requests.Templates;

namespace Addevent.Api;

public sealed class Templates
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Templates(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List calendar templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Template"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCalendarTemplatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of your calendar landing page *or* embeddable calendar templates. The templates are returned sorted by creation date, with the most recent templates appearing first.
    /// </remarks>
    public Task<IReadOnlyList<Template>> ListCalendarTemplates(ListCalendarTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/calendars/templates"),
            [],
            [new Param("type", request.Type)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Template>>(),
            ListCalendarTemplatesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List event templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Template"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEventTemplatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of your event landing page templates. The templates are returned sorted by creation date, with the most recent templates appearing first.
    /// </remarks>
    public Task<IReadOnlyList<Template>> ListEventTemplates(ListEventTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/events/templates"),
            [],
            [new Param("type", request.Type)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Template>>(),
            ListEventTemplatesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List RSVP forms
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="RsvpForm"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of your RSVP forms. The RSVP forms are returned sorted by creation date, with the most recent forms appearing first.
    /// </remarks>
    public Task<IReadOnlyList<RsvpForm>> ListRsvpForms(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/events/rsvp-forms"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<RsvpForm>>(),
            RawErrorResponse.Instance,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
