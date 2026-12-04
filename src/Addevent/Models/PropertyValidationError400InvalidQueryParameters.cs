using System.Text.Json.Serialization;
using Addevent.Core.Models;

namespace Addevent.Models;

/// <summary>
/// An array of invalid parameter names, and the associated reason that the property is invalid.
/// </summary>
public record PropertyValidationError400InvalidQueryParameters
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
