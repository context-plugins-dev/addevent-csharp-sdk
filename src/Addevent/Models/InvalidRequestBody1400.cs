using System.Collections.Generic;
using System.Text.Json.Serialization;
using Addevent.Core.Models;

namespace Addevent.Models;

public record InvalidRequestBody1400
{
    /// <summary>
    /// A UUID which can be used to troubleshoot the error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error_id")]
    public string? ErrorId { get; init; }

    /// <summary>
    /// Additional information about the error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error_message")]
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// An array of invalid property names, and the associated reason that the property is invalid.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("property_validation_errors")]
    public IReadOnlyList<PropertyValidationErrorCalendarAndEventCalendarsApi>? PropertyValidationErrors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
