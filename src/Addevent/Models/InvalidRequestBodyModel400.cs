using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Addevent.Core.Extensions;
using Addevent.Core.Models;

namespace Addevent.Models;

public record InvalidRequestBodyModel400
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

    public virtual bool Equals(InvalidRequestBodyModel400? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ErrorId.ValueEquals(other.ErrorId)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && PropertyValidationErrors.ValueEquals(other.PropertyValidationErrors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ErrorId);
        hash.AddValue(ErrorMessage);
        hash.AddValue(PropertyValidationErrors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
