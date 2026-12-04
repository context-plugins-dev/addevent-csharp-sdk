using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Addevent.Core.ErrorResponse;
using Addevent.Core.Models;
using Addevent.Models;

namespace Addevent.Errors;

public sealed class SearchCalendarsError : ApiError
{
    private readonly Optional<InvalidQueryParametersSearchCalendars400> _invalidQueryParametersSearchCalendars400Value;

    private SearchCalendarsError(Optional<InvalidQueryParametersSearchCalendars400> invalidQueryParametersSearchCalendars400Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _invalidQueryParametersSearchCalendars400Value = invalidQueryParametersSearchCalendars400Value;
    }

    private static SearchCalendarsError AsInvalidQueryParametersSearchCalendars400(InvalidQueryParametersSearchCalendars400 value) =>
        new(Optional<InvalidQueryParametersSearchCalendars400>.Some(value), default);

    private static SearchCalendarsError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetInvalidQueryParametersSearchCalendars400([NotNullWhen(true)] out InvalidQueryParametersSearchCalendars400? value) =>
        _invalidQueryParametersSearchCalendars400Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<InvalidQueryParametersSearchCalendars400, TResult> onInvalidQueryParametersSearchCalendars400,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidQueryParametersSearchCalendars400(
                out var invalidQueryParametersSearchCalendars400Value) => onInvalidQueryParametersSearchCalendars400(
                invalidQueryParametersSearchCalendars400Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchCalendarsError)} holds no value.")
        };

    public void Match(Action<InvalidQueryParametersSearchCalendars400> onInvalidQueryParametersSearchCalendars400,
        Action<RawError> otherwise)
    {
        if (TryGetInvalidQueryParametersSearchCalendars400(
            out var invalidQueryParametersSearchCalendars400Value)) onInvalidQueryParametersSearchCalendars400(
            invalidQueryParametersSearchCalendars400Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchCalendarsError)} holds no value.");
    }

    private static Task<SearchCalendarsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidQueryParametersSearchCalendars400>().As(
                AsInvalidQueryParametersSearchCalendars400),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchCalendarsError> Response { get; } = new(Create);
}
