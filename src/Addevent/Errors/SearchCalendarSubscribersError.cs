using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Addevent.Core.ErrorResponse;
using Addevent.Core.Models;
using Addevent.Models;

namespace Addevent.Errors;

public sealed class SearchCalendarSubscribersError : ApiError
{
    private readonly Optional<InvalidQueryParameters1400> _invalidQueryParameters1400Value;

    private SearchCalendarSubscribersError(Optional<InvalidQueryParameters1400> invalidQueryParameters1400Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _invalidQueryParameters1400Value = invalidQueryParameters1400Value;
    }

    private static SearchCalendarSubscribersError AsInvalidQueryParameters1400(InvalidQueryParameters1400 value) =>
        new(Optional<InvalidQueryParameters1400>.Some(value), default);

    private static SearchCalendarSubscribersError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetInvalidQueryParameters1400([NotNullWhen(true)] out InvalidQueryParameters1400? value) =>
        _invalidQueryParameters1400Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<InvalidQueryParameters1400, TResult> onInvalidQueryParameters1400,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidQueryParameters1400(
                out var invalidQueryParameters1400Value) => onInvalidQueryParameters1400(
                invalidQueryParameters1400Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchCalendarSubscribersError)} holds no value.")
        };

    public void Match(Action<InvalidQueryParameters1400> onInvalidQueryParameters1400, Action<RawError> otherwise)
    {
        if (TryGetInvalidQueryParameters1400(out var invalidQueryParameters1400Value)) onInvalidQueryParameters1400(
            invalidQueryParameters1400Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchCalendarSubscribersError)} holds no value.");
    }

    private static Task<SearchCalendarSubscribersError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidQueryParameters1400>().As(AsInvalidQueryParameters1400),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchCalendarSubscribersError> Response { get; } = new(Create);
}
