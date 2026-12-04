using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Addevent.Core.ErrorResponse;
using Addevent.Core.Models;
using Addevent.Models;

namespace Addevent.Errors;

public sealed class SearchRsvpAttendeesError : ApiError
{
    private readonly Optional<InvalidQueryParametersSearchRsvpAttendees400> _invalidQueryParametersSearchRsvpAttendees400Value;

    private SearchRsvpAttendeesError(Optional<InvalidQueryParametersSearchRsvpAttendees400> invalidQueryParametersSearchRsvpAttendees400Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _invalidQueryParametersSearchRsvpAttendees400Value = invalidQueryParametersSearchRsvpAttendees400Value;
    }

    private static SearchRsvpAttendeesError AsInvalidQueryParametersSearchRsvpAttendees400(InvalidQueryParametersSearchRsvpAttendees400 value) =>
        new(Optional<InvalidQueryParametersSearchRsvpAttendees400>.Some(value), default);

    private static SearchRsvpAttendeesError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetInvalidQueryParametersSearchRsvpAttendees400([NotNullWhen(true)] out InvalidQueryParametersSearchRsvpAttendees400? value) =>
        _invalidQueryParametersSearchRsvpAttendees400Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<InvalidQueryParametersSearchRsvpAttendees400, TResult> onInvalidQueryParametersSearchRsvpAttendees400,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidQueryParametersSearchRsvpAttendees400(
                out var invalidQueryParametersSearchRsvpAttendees400Value) => onInvalidQueryParametersSearchRsvpAttendees400(
                invalidQueryParametersSearchRsvpAttendees400Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchRsvpAttendeesError)} holds no value.")
        };

    public void Match(Action<InvalidQueryParametersSearchRsvpAttendees400> onInvalidQueryParametersSearchRsvpAttendees400,
        Action<RawError> otherwise)
    {
        if (TryGetInvalidQueryParametersSearchRsvpAttendees400(
            out var invalidQueryParametersSearchRsvpAttendees400Value)) onInvalidQueryParametersSearchRsvpAttendees400(
            invalidQueryParametersSearchRsvpAttendees400Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchRsvpAttendeesError)} holds no value.");
    }

    private static Task<SearchRsvpAttendeesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidQueryParametersSearchRsvpAttendees400>().As(
                AsInvalidQueryParametersSearchRsvpAttendees400),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchRsvpAttendeesError> Response { get; } = new(Create);
}
