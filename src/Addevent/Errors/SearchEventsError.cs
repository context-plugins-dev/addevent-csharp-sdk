using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Addevent.Core.ErrorResponse;
using Addevent.Core.Models;
using Addevent.Models;

namespace Addevent.Errors;

public sealed class SearchEventsError : ApiError
{
    private readonly Optional<InvalidQueryParametersSearchEvents400> _invalidQueryParametersSearchEvents400Value;

    private SearchEventsError(Optional<InvalidQueryParametersSearchEvents400> invalidQueryParametersSearchEvents400Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _invalidQueryParametersSearchEvents400Value = invalidQueryParametersSearchEvents400Value;
    }

    private static SearchEventsError AsInvalidQueryParametersSearchEvents400(InvalidQueryParametersSearchEvents400 value) =>
        new(Optional<InvalidQueryParametersSearchEvents400>.Some(value), default);

    private static SearchEventsError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetInvalidQueryParametersSearchEvents400([NotNullWhen(true)] out InvalidQueryParametersSearchEvents400? value) =>
        _invalidQueryParametersSearchEvents400Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<InvalidQueryParametersSearchEvents400, TResult> onInvalidQueryParametersSearchEvents400,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidQueryParametersSearchEvents400(
                out var invalidQueryParametersSearchEvents400Value) => onInvalidQueryParametersSearchEvents400(
                invalidQueryParametersSearchEvents400Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchEventsError)} holds no value.")
        };

    public void Match(Action<InvalidQueryParametersSearchEvents400> onInvalidQueryParametersSearchEvents400,
        Action<RawError> otherwise)
    {
        if (TryGetInvalidQueryParametersSearchEvents400(
            out var invalidQueryParametersSearchEvents400Value)) onInvalidQueryParametersSearchEvents400(
            invalidQueryParametersSearchEvents400Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchEventsError)} holds no value.");
    }

    private static Task<SearchEventsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidQueryParametersSearchEvents400>().As(AsInvalidQueryParametersSearchEvents400),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchEventsError> Response { get; } = new(Create);
}
