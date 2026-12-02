using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Addevent.Core.ErrorResponse;
using Addevent.Core.Models;
using Addevent.Models;

namespace Addevent.Errors;

public sealed class CreateRsvpAttendeeError : ApiError
{
    private readonly Optional<InvalidRequestBody1400> _invalidRequestBody1400Value;

    private CreateRsvpAttendeeError(Optional<InvalidRequestBody1400> invalidRequestBody1400Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _invalidRequestBody1400Value = invalidRequestBody1400Value;
    }

    private static CreateRsvpAttendeeError AsInvalidRequestBody1400(InvalidRequestBody1400 value) =>
        new(Optional<InvalidRequestBody1400>.Some(value), default);

    private static CreateRsvpAttendeeError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetInvalidRequestBody1400([NotNullWhen(true)] out InvalidRequestBody1400? value) =>
        _invalidRequestBody1400Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<InvalidRequestBody1400, TResult> onInvalidRequestBody1400,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidRequestBody1400(out var invalidRequestBody1400Value) => onInvalidRequestBody1400(
                invalidRequestBody1400Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateRsvpAttendeeError)} holds no value.")
        };

    public void Match(Action<InvalidRequestBody1400> onInvalidRequestBody1400, Action<RawError> otherwise)
    {
        if (TryGetInvalidRequestBody1400(out var invalidRequestBody1400Value)) onInvalidRequestBody1400(
            invalidRequestBody1400Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateRsvpAttendeeError)} holds no value.");
    }

    private static Task<CreateRsvpAttendeeError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidRequestBody1400>().As(AsInvalidRequestBody1400),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateRsvpAttendeeError> Response { get; } = new(Create);
}
