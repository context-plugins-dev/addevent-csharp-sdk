using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Addevent.Core.ErrorResponse;
using Addevent.Core.Models;
using Addevent.Models;

namespace Addevent.Errors;

public sealed class ListCalendarTemplatesError : ApiError
{
    private readonly Optional<InvalidQueryParametersModel400> _invalidQueryParametersModel400Value;

    private ListCalendarTemplatesError(Optional<InvalidQueryParametersModel400> invalidQueryParametersModel400Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _invalidQueryParametersModel400Value = invalidQueryParametersModel400Value;
    }

    private static ListCalendarTemplatesError AsInvalidQueryParametersModel400(InvalidQueryParametersModel400 value) =>
        new(Optional<InvalidQueryParametersModel400>.Some(value), default);

    private static ListCalendarTemplatesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetInvalidQueryParametersModel400([NotNullWhen(true)] out InvalidQueryParametersModel400? value) =>
        _invalidQueryParametersModel400Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<InvalidQueryParametersModel400, TResult> onInvalidQueryParametersModel400,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidQueryParametersModel400(
                out var invalidQueryParametersModel400Value) => onInvalidQueryParametersModel400(
                invalidQueryParametersModel400Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListCalendarTemplatesError)} holds no value.")
        };

    public void Match(Action<InvalidQueryParametersModel400> onInvalidQueryParametersModel400,
        Action<RawError> otherwise)
    {
        if (TryGetInvalidQueryParametersModel400(
            out var invalidQueryParametersModel400Value)) onInvalidQueryParametersModel400(
            invalidQueryParametersModel400Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListCalendarTemplatesError)} holds no value.");
    }

    private static Task<ListCalendarTemplatesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidQueryParametersModel400>().As(AsInvalidQueryParametersModel400),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListCalendarTemplatesError> Response { get; } = new(Create);
}
