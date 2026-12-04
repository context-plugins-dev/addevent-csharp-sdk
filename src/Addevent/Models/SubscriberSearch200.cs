using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Addevent.Core.Extensions;
using Addevent.Core.Models;

namespace Addevent.Models;

public record SubscriberSearch200
{
    /// <summary>
    /// Meta data about the search results and paging.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pagination")]
    public PaginationModel? Pagination { get; init; }

    /// <summary>
    /// Links to additional search results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public Links? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscribers")]
    public IReadOnlyList<Subscriber>? Subscribers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SubscriberSearch200? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Pagination.ValueEquals(other.Pagination)
            && Links.ValueEquals(other.Links)
            && Subscribers.ValueEquals(other.Subscribers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Pagination);
        hash.AddValue(Links);
        hash.AddValue(Subscribers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
