using System;
using System.Text.Json.Serialization;
using Addevent.Core.Enum;

namespace Addevent.Models.Enums;

/// <summary>
/// Indicates whether the event appears as *free* or *busy* when the user adds it to their calendar. Accepts the following values:
/// * <c>free</c>: the event appears as free and does not block the user's calendars
/// * <c>busy</c>: the event appears as busy and blocks the user's calendar
/// * <c>default</c>: the event uses the user's default free/busy setting
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FreeBusy>))]
public sealed record FreeBusy : OpenStringEnum<FreeBusy>
{
    private FreeBusy(string value) : base(value)
    {
    }

    public static readonly FreeBusy Free = new("free");

    public static readonly FreeBusy Busy = new("busy");

    public static readonly FreeBusy Default = new("default");

    public TResult Match<TResult>(Func<TResult> onFree,
        Func<TResult> onBusy,
        Func<TResult> onDefault,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Free => onFree(),
            _ when this == Busy => onBusy(),
            _ when this == Default => onDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onFree, Action onBusy, Action onDefault, Action<string> otherwise)
    {
        if (this == Free) onFree();
        else if (this == Busy) onBusy();
        else if (this == Default) onDefault();
        else otherwise(Value);
    }
}
