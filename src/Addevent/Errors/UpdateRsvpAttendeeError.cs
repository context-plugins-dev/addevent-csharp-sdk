using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Addevent.Core.ErrorResponse;
using Addevent.Core.Models;
using Addevent.Models;

namespace Addevent.Errors;

public sealed class UpdateRsvpAttendeeError : ApiError
{
    private readonly Optional<InvalidRequestBody1400> _invalidRequestBody1400Value;

    private readonly Optional<RawError> _noContentValue;

    private UpdateRsvpAttendeeError(Optional<InvalidRequestBody1400> invalidRequestBody1400Value,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _invalidRequestBody1400Value = invalidRequestBody1400Value;
        _noContentValue = noContentValue;
    }

    private static UpdateRsvpAttendeeError AsInvalidRequestBody1400(InvalidRequestBody1400 value) =>
        new(Optional<InvalidRequestBody1400>.Some(value), default, default);

    private static UpdateRsvpAttendeeError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default);

    private static UpdateRsvpAttendeeError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetInvalidRequestBody1400([NotNullWhen(true)] out InvalidRequestBody1400? value) =>
        _invalidRequestBody1400Value.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InvalidRequestBody1400, TResult> onInvalidRequestBody1400,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidRequestBody1400(out var invalidRequestBody1400Value) => onInvalidRequestBody1400(
                invalidRequestBody1400Value),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateRsvpAttendeeError)} holds no value.")
        };

    public void Match(Action<InvalidRequestBody1400> onInvalidRequestBody1400,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetInvalidRequestBody1400(out var invalidRequestBody1400Value)) onInvalidRequestBody1400(
            invalidRequestBody1400Value);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateRsvpAttendeeError)} holds no value.");
    }

    private static Task<UpdateRsvpAttendeeError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidRequestBody1400>().As(AsInvalidRequestBody1400),
            404 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateRsvpAttendeeError> Response { get; } = new(Create);
}
