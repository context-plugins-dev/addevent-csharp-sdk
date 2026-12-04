using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Addevent.Core.Extensions;
using Addevent.Core.Models;

namespace Addevent.Models;

public record Subscriber
{
    /// <summary>
    /// Unique identifier of the calendar subscriber.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The ID of the calendar that this subscriber is associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("calendar_id")]
    public string? CalendarId { get; init; }

    /// <summary>
    /// Indicates whether the calendar subscriber's feed has recently updated or if the subscriber is blocked. Subscriber status is one of the following values:
    /// * <c>active</c>: the calendar feed has synced within the last 30 days
    /// * <c>inactive</c>: the calendar feed has not synced within the last 30 days
    /// * <c>blocked</c>: the subscriber has been blocked by the calendar owner. The calendar feed appears as empty for the subscriber
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscriber_status")]
    public string? SubscriberStatus { get; init; }

    /// <summary>
    /// Calendar service that was used to subscribe to the calendar. Calendar type is one of the following values: <c>apple</c>, <c>appleical</c>, <c>google</c>, <c>office365</c>, <c>outlook</c>, <c>outlookcom</c>, <c>yahoo</c>, <c>other</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("calendar_type")]
    public string? CalendarType { get; init; }

    /// <summary>
    /// The number of times that the subscriber's calendar feed has synced.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sync_count")]
    public int? SyncCount { get; init; }

    /// <summary>
    /// Time at which the subscriber last pulled an updated calendar feed. The subscriber's calendar should reflect the AddEvent calendar at this point in time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("synced")]
    public string? Synced { get; init; }

    /// <summary>
    /// The values entered by the user in the subscriber form before subscribing to this calendar. If users can subscribe to the calendar anonymously, then this object will be empty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscriber_form_data")]
    public IReadOnlyDictionary<string, JsonElement>? SubscriberFormData
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The names of the input fields for the subscriber form. The names of these input fields can be matched to the values entered by the subscriber using the keys of both objects. If users can subscribe to the calendar anonymously, then this object will be empty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscriber_form_labels")]
    public IReadOnlyDictionary<string, JsonElement>? SubscriberFormLabels
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The user's location where they subscribed to a calendar or RSVPd to an event. Note that for users that are located in regions covered by GDPR, this data is automatically annonymized. You can also choose to annonymize all geolcation data collection for your account from your settings page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geo_location")]
    public Geolocation? GeoLocation { get; init; }

    /// <summary>
    /// Time at which the subscriber was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created")]
    public string? Created { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Subscriber? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && CalendarId.ValueEquals(other.CalendarId)
            && SubscriberStatus.ValueEquals(other.SubscriberStatus)
            && CalendarType.ValueEquals(other.CalendarType)
            && SyncCount.ValueEquals(other.SyncCount)
            && Synced.ValueEquals(other.Synced)
            && SubscriberFormData.ValueEquals(other.SubscriberFormData)
            && SubscriberFormLabels.ValueEquals(other.SubscriberFormLabels)
            && GeoLocation.ValueEquals(other.GeoLocation)
            && Created.ValueEquals(other.Created)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(CalendarId);
        hash.AddValue(SubscriberStatus);
        hash.AddValue(CalendarType);
        hash.AddValue(SyncCount);
        hash.AddValue(Synced);
        hash.AddValue(SubscriberFormData);
        hash.AddValue(SubscriberFormLabels);
        hash.AddValue(GeoLocation);
        hash.AddValue(Created);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
