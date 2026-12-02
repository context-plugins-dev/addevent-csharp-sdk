using System;
using System.Text.Json.Serialization;
using Addevent.Core.Enum;

namespace Addevent.Models.Enums;

/// <summary>
/// The attendee's response to the event. The following responses are allowed: <c>going</c>, <c>maybe</c>, <c>not-going</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Attending>))]
public sealed record Attending : OpenStringEnum<Attending>
{
    private Attending(string value) : base(value)
    {
    }

    public static readonly Attending Going = new("going");

    public static readonly Attending Maybe = new("maybe");

    public static readonly Attending NotGoing = new("not-going");

    public TResult Match<TResult>(Func<TResult> onGoing,
        Func<TResult> onMaybe,
        Func<TResult> onNotGoing,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Going => onGoing(),
            _ when this == Maybe => onMaybe(),
            _ when this == NotGoing => onNotGoing(),
            _ => otherwise(Value)
        };

    public void Match(Action onGoing, Action onMaybe, Action onNotGoing, Action<string> otherwise)
    {
        if (this == Going) onGoing();
        else if (this == Maybe) onMaybe();
        else if (this == NotGoing) onNotGoing();
        else otherwise(Value);
    }
}
