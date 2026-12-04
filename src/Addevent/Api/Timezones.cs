using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Addevent.Core;
using Addevent.Core.Authentication;
using Addevent.Core.ErrorResponse;
using Addevent.Core.Exceptions;
using Addevent.Core.Request;
using Addevent.Core.Response;
using Addevent.Models;

namespace Addevent.Api;

public sealed class Timezones
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Timezones(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// List timezones
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Timezone"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of timezones that are supported by AddEvent. The timezones are returned sorted by their offset from UTC, from negative offsets to positive.
    /// </remarks>
    public Task<IReadOnlyList<Timezone>> ListTimezones(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/timezones"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Timezone>>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
