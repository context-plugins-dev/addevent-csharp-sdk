using System;
using System.Text.Json.Serialization;
using Addevent.Core.Enum;

namespace Addevent.Models.Enums;

/// <summary>
/// By default, no attendee confirmation or organizer notification emails are sent when a new RSVP attendee is created via the API. If this parameter is set to <c>active</c> then when a new RSVP attendee is created via the API:
/// <list type="bullet">
///   <item><description>an attendee confirmation email is sent to the RSVP attendee's email address if confirmation emails are enabled for the event</description></item>
///   <item><description>an internal organizer notification email is sent to to the organizer notification email addresses listed under RSVP settings(<c>notify_emails</c>) if <c>notify_frequency</c> is set to <c>all</c> for an event.</description></item>
/// </list>
/// <para>
/// Note that attendee reminder and follow-up emails are not affected by this setting.
/// </para>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Notify>))]
public sealed record Notify : OpenStringEnum<Notify>
{
    private Notify(string value) : base(value)
    {
    }

    public static readonly Notify Active = new("active");

    public TResult Match<TResult>(Func<TResult> onActive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else otherwise(Value);
    }
}
