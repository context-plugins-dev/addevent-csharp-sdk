using System;
using System.Text.Json.Serialization;
using Addevent.Core.Enum;

namespace Addevent.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Attending1>))]
public sealed record Attending1 : OpenStringEnum<Attending1>
{
    private Attending1(string value) : base(value)
    {
    }

    public static readonly Attending1 Going = new("going");

    public static readonly Attending1 Maybe = new("maybe");

    public static readonly Attending1 NotGoing = new("not-going");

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
