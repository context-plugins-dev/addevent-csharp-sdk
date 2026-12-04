using Addevent.Models.Enums;

namespace Addevent.Requests.Templates;

/// <summary>
/// The inputs of the ListEventTemplates operation.
/// </summary>
public sealed record ListEventTemplatesRequest
{
    /// <summary>
    /// The type of event template to return. The only allowed value is <c>event-landing</c>.
    /// </summary>
    public TypeListEventTemplates Type { get; init; } = TypeListEventTemplates.EventLanding;
}
