using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Addevent.Core.ErrorResponse;
using Addevent.Core.Models;
using Addevent.Models;

namespace Addevent.Errors;

public sealed class SearchCalendarSubscribersError : ApiError
{
    private readonly Optional<InvalidQueryParametersSearchCalendarSubscribers400> _invalidQueryParametersSearchCalendarSubscribers400Value;

    private SearchCalendarSubscribersError(Optional<InvalidQueryParametersSearchCalendarSubscribers400> invalidQueryParametersSearchCalendarSubscribers400Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _invalidQueryParametersSearchCalendarSubscribers400Value =
            invalidQueryParametersSearchCalendarSubscribers400Value;
    }

    private static SearchCalendarSubscribersError AsInvalidQueryParametersSearchCalendarSubscribers400(InvalidQueryParametersSearchCalendarSubscribers400 value) =>
        new(Optional<InvalidQueryParametersSearchCalendarSubscribers400>.Some(value), default);

    private static SearchCalendarSubscribersError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetInvalidQueryParametersSearchCalendarSubscribers400([NotNullWhen(true)] out InvalidQueryParametersSearchCalendarSubscribers400? value) =>
        _invalidQueryParametersSearchCalendarSubscribers400Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<InvalidQueryParametersSearchCalendarSubscribers400, TResult> onInvalidQueryParametersSearchCalendarSubscribers400,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidQueryParametersSearchCalendarSubscribers400(
                out var invalidQueryParametersSearchCalendarSubscribers400Value) => onInvalidQueryParametersSearchCalendarSubscribers400(
                invalidQueryParametersSearchCalendarSubscribers400Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchCalendarSubscribersError)} holds no value.")
        };

    public void Match(Action<InvalidQueryParametersSearchCalendarSubscribers400> onInvalidQueryParametersSearchCalendarSubscribers400,
        Action<RawError> otherwise)
    {
        if (TryGetInvalidQueryParametersSearchCalendarSubscribers400(
            out var invalidQueryParametersSearchCalendarSubscribers400Value)) onInvalidQueryParametersSearchCalendarSubscribers400(
            invalidQueryParametersSearchCalendarSubscribers400Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchCalendarSubscribersError)} holds no value.");
    }

    private static Task<SearchCalendarSubscribersError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidQueryParametersSearchCalendarSubscribers400>().As(
                AsInvalidQueryParametersSearchCalendarSubscribers400),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchCalendarSubscribersError> Response { get; } = new(Create);
}
