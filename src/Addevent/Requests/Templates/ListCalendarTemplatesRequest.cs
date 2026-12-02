using Addevent.Models.Enums;

namespace Addevent.Requests.Templates;

/// <summary>
/// The inputs of the ListCalendarTemplates operation.
/// </summary>
public sealed record ListCalendarTemplatesRequest
{
    /// <summary>
    /// The type of calendar template to return. Allowed values are <c>calendar-landing</c> or <c>embeddable-calendar</c>.
    /// </summary>
    public TypeEnum Type { get; init; } = TypeEnum.CalendarLanding;
}
