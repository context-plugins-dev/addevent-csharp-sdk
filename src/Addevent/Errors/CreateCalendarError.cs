using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Addevent.Core.ErrorResponse;
using Addevent.Core.Models;
using Addevent.Models;

namespace Addevent.Errors;

public sealed class CreateCalendarError : ApiError
{
    private readonly Optional<InvalidRequestBodyModel400> _invalidRequestBodyModel400Value;

    private CreateCalendarError(Optional<InvalidRequestBodyModel400> invalidRequestBodyModel400Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _invalidRequestBodyModel400Value = invalidRequestBodyModel400Value;
    }

    private static CreateCalendarError AsInvalidRequestBodyModel400(InvalidRequestBodyModel400 value) =>
        new(Optional<InvalidRequestBodyModel400>.Some(value), default);

    private static CreateCalendarError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetInvalidRequestBodyModel400([NotNullWhen(true)] out InvalidRequestBodyModel400? value) =>
        _invalidRequestBodyModel400Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<InvalidRequestBodyModel400, TResult> onInvalidRequestBodyModel400,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidRequestBodyModel400(
                out var invalidRequestBodyModel400Value) => onInvalidRequestBodyModel400(
                invalidRequestBodyModel400Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateCalendarError)} holds no value.")
        };

    public void Match(Action<InvalidRequestBodyModel400> onInvalidRequestBodyModel400, Action<RawError> otherwise)
    {
        if (TryGetInvalidRequestBodyModel400(out var invalidRequestBodyModel400Value)) onInvalidRequestBodyModel400(
            invalidRequestBodyModel400Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateCalendarError)} holds no value.");
    }

    private static Task<CreateCalendarError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidRequestBodyModel400>().As(AsInvalidRequestBodyModel400),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateCalendarError> Response { get; } = new(Create);
}
