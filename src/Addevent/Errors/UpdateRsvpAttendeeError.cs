using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Addevent.Core.ErrorResponse;
using Addevent.Core.Models;
using Addevent.Models;

namespace Addevent.Errors;

public sealed class UpdateRsvpAttendeeError : ApiError
{
    private readonly Optional<InvalidRequestBodyModel400> _invalidRequestBodyModel400Value;

    private readonly Optional<RawError> _noContentValue;

    private UpdateRsvpAttendeeError(Optional<InvalidRequestBodyModel400> invalidRequestBodyModel400Value,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _invalidRequestBodyModel400Value = invalidRequestBodyModel400Value;
        _noContentValue = noContentValue;
    }

    private static UpdateRsvpAttendeeError AsInvalidRequestBodyModel400(InvalidRequestBodyModel400 value) =>
        new(Optional<InvalidRequestBodyModel400>.Some(value), default, default);

    private static UpdateRsvpAttendeeError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default);

    private static UpdateRsvpAttendeeError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetInvalidRequestBodyModel400([NotNullWhen(true)] out InvalidRequestBodyModel400? value) =>
        _invalidRequestBodyModel400Value.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InvalidRequestBodyModel400, TResult> onInvalidRequestBodyModel400,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidRequestBodyModel400(
                out var invalidRequestBodyModel400Value) => onInvalidRequestBodyModel400(
                invalidRequestBodyModel400Value),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateRsvpAttendeeError)} holds no value.")
        };

    public void Match(Action<InvalidRequestBodyModel400> onInvalidRequestBodyModel400,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetInvalidRequestBodyModel400(out var invalidRequestBodyModel400Value)) onInvalidRequestBodyModel400(
            invalidRequestBodyModel400Value);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateRsvpAttendeeError)} holds no value.");
    }

    private static Task<UpdateRsvpAttendeeError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidRequestBodyModel400>().As(AsInvalidRequestBodyModel400),
            404 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateRsvpAttendeeError> Response { get; } = new(Create);
}
