# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AddeventClient](src/Addevent/AddeventClient.cs)

## CalendarSubscribers

> Source: [CalendarSubscribers](src/Addevent/Api/CalendarSubscribers.cs)

<details>
<summary><code>Task DeleteCalendarSubscriber(DeleteCalendarSubscriberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permenantly deletes a calendar subscriber. It cannot be undone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CalendarSubscribers.DeleteCalendarSubscriber(new DeleteCalendarSubscriberRequest
    {
        SubscriberId = "some example string",
    });
}
catch (ApiException<DeleteCalendarSubscriberError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCalendarSubscriberRequest](src/Addevent/Requests/CalendarSubscribers/DeleteCalendarSubscriberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[DeleteCalendarSubscriberError](src/Addevent/Errors/DeleteCalendarSubscriberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Subscriber&gt; RetrieveCalendarSubscriber(RetrieveCalendarSubscriberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a calendar subscriber object.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CalendarSubscribers.RetrieveCalendarSubscriber(new RetrieveCalendarSubscriberRequest
    {
        SubscriberId = "some example string",
    });
    // TODO: Handle 'response' of type Subscriber
}
catch (ApiException<RetrieveCalendarSubscriberError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveCalendarSubscriberRequest](src/Addevent/Requests/CalendarSubscribers/RetrieveCalendarSubscriberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Subscriber](src/Addevent/Models/Subscriber.cs)</code>

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[RetrieveCalendarSubscriberError](src/Addevent/Errors/RetrieveCalendarSubscriberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SubscriberSearch200&gt; SearchCalendarSubscribers(SearchCalendarSubscribersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search for calendar subscribers that have been previously created. Returns a search result object that contains a `subscribers` property that contains an array of up to `page_size` calendar subscribers. If no calendar subscribers match the query, the resulting array will be empty.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CalendarSubscribers.SearchCalendarSubscribers(new SearchCalendarSubscribersRequest());
    // TODO: Handle 'response' of type SubscriberSearch200
}
catch (ApiException<SearchCalendarSubscribersError> ex)
{
    if (ex.Error.TryGetInvalidQueryParametersSearchCalendarSubscribers400(out var error))
    {
        // TODO: Handle 'error' of type InvalidQueryParametersSearchCalendarSubscribers400
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchCalendarSubscribersRequest](src/Addevent/Requests/CalendarSubscribers/SearchCalendarSubscribersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SubscriberSearch200](src/Addevent/Models/SubscriberSearch200.cs)</code>

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[SearchCalendarSubscribersError](src/Addevent/Errors/SearchCalendarSubscribersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Calendars

> Source: [Calendars](src/Addevent/Api/Calendars.cs)

<details>
<summary><code>Task&lt;Calendar&gt; CreateCalendar(CreateCalendarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new calendar.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Calendars.CreateCalendar(new CreateCalendarRequest { Body = new CalendarInput() });
    // TODO: Handle 'response' of type Calendar
}
catch (ApiException<CreateCalendarError> ex)
{
    if (ex.Error.TryGetInvalidRequestBodyModel400(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestBodyModel400
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCalendarRequest](src/Addevent/Requests/Calendars/CreateCalendarRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Calendar](src/Addevent/Models/Calendar.cs)</code>

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[CreateCalendarError](src/Addevent/Errors/CreateCalendarError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCalendar(DeleteCalendarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permenantly deletes a calendar. It cannot be undone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Calendars.DeleteCalendar(new DeleteCalendarRequest { CalendarId = "some example string" });
}
catch (ApiException<DeleteCalendarError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCalendarRequest](src/Addevent/Requests/Calendars/DeleteCalendarRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[DeleteCalendarError](src/Addevent/Errors/DeleteCalendarError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Calendar&gt; RetrieveCalendar(RetrieveCalendarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a calendar object.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Calendars.RetrieveCalendar(new RetrieveCalendarRequest
    {
        CalendarId = "some example string",
    });
    // TODO: Handle 'response' of type Calendar
}
catch (ApiException<RetrieveCalendarError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveCalendarRequest](src/Addevent/Requests/Calendars/RetrieveCalendarRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Calendar](src/Addevent/Models/Calendar.cs)</code>

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[RetrieveCalendarError](src/Addevent/Errors/RetrieveCalendarError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CalendarSearch200&gt; SearchCalendars(SearchCalendarsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search for calendars you've previously created. Returns a search result object that contains a `calendar` property that contains an array of up to `page_size` calendars. If no calendars match the query, the resulting array will be empty.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Calendars.SearchCalendars(new SearchCalendarsRequest());
    // TODO: Handle 'response' of type CalendarSearch200
}
catch (ApiException<SearchCalendarsError> ex)
{
    if (ex.Error.TryGetInvalidQueryParametersSearchCalendars400(out var error))
    {
        // TODO: Handle 'error' of type InvalidQueryParametersSearchCalendars400
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchCalendarsRequest](src/Addevent/Requests/Calendars/SearchCalendarsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CalendarSearch200](src/Addevent/Models/CalendarSearch200.cs)</code>

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[SearchCalendarsError](src/Addevent/Errors/SearchCalendarsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Calendar&gt; UpdateCalendar(UpdateCalendarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a calendar by setting the values of the parameters passed. Any parameters not provided will be left unchanged. This request accepts mostly the same properties as the calendar creation call.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Calendars.UpdateCalendar(new UpdateCalendarRequest
    {
        CalendarId = "some example string",
        Body = new CalendarInput(),
    });
    // TODO: Handle 'response' of type Calendar
}
catch (ApiException<UpdateCalendarError> ex)
{
    if (ex.Error.TryGetInvalidRequestBodyModel400(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestBodyModel400
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCalendarRequest](src/Addevent/Requests/Calendars/UpdateCalendarRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Calendar](src/Addevent/Models/Calendar.cs)</code>

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[UpdateCalendarError](src/Addevent/Errors/UpdateCalendarError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Events

> Source: [Events](src/Addevent/Api/Events.cs)

<details>
<summary><code>Task&lt;Event&gt; CreateEvent(CreateEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new event on an existing calendar.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Events.CreateEvent(new CreateEventRequest
    {
        Body = new EventInput
        {
            Title = "Event name",
            DatetimeStart = "2024-06-01 10:00",
            DatetimeEnd = "2024-06-01 11:00",
            Timezone = "America/Los_Angeles",
            RecurringRule = "FREQ=DAILY;COUNT=2",
            LandingPageTemplateId = "default",
            RsvpFormId = "default",
        },
    });
    // TODO: Handle 'response' of type Event
}
catch (ApiException<CreateEventError> ex)
{
    if (ex.Error.TryGetInvalidRequestBodyModel400(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestBodyModel400
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEventRequest](src/Addevent/Requests/Events/CreateEventRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Event](src/Addevent/Models/Event.cs)</code>

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[CreateEventError](src/Addevent/Errors/CreateEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteEvent(DeleteEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permenantly deletes an event. It cannot be undone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Events.DeleteEvent(new DeleteEventRequest { EventId = "some example string" });
}
catch (ApiException<DeleteEventError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEventRequest](src/Addevent/Requests/Events/DeleteEventRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[DeleteEventError](src/Addevent/Errors/DeleteEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Event&gt; RetrieveEvent(RetrieveEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves an event object.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Events.RetrieveEvent(new RetrieveEventRequest { EventId = "some example string" });
    // TODO: Handle 'response' of type Event
}
catch (ApiException<RetrieveEventError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveEventRequest](src/Addevent/Requests/Events/RetrieveEventRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Event](src/Addevent/Models/Event.cs)</code>

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[RetrieveEventError](src/Addevent/Errors/RetrieveEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EventSearch200&gt; SearchEvents(SearchEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search for events you've previously created. Returns a search result object that contains an `events` property that contains an array of up to `page_size` events. If no events match the query, the resulting array will be empty.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Events.SearchEvents(new SearchEventsRequest());
    // TODO: Handle 'response' of type EventSearch200
}
catch (ApiException<SearchEventsError> ex)
{
    if (ex.Error.TryGetInvalidQueryParametersSearchEvents400(out var error))
    {
        // TODO: Handle 'error' of type InvalidQueryParametersSearchEvents400
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchEventsRequest](src/Addevent/Requests/Events/SearchEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EventSearch200](src/Addevent/Models/EventSearch200.cs)</code>

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[SearchEventsError](src/Addevent/Errors/SearchEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Event&gt; UpdateEvent(UpdateEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an event by setting the values of the parameters passed. Any parameters not provided will be left unchanged. This request accepts mostly the same properties as the event creation call.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Events.UpdateEvent(new UpdateEventRequest
    {
        EventId = "some example string",
        Body = new EventInputUpdate
        {
            Title = "Event name",
            DatetimeStart = "2024-06-01 10:00",
            DatetimeEnd = "2024-06-01 11:00",
            Timezone = "America/Los_Angeles",
            RecurringRule = "FREQ=DAILY;COUNT=2",
            LandingPageTemplateId = "default",
            RsvpFormId = "default",
        },
    });
    // TODO: Handle 'response' of type Event
}
catch (ApiException<UpdateEventError> ex)
{
    if (ex.Error.TryGetInvalidRequestBodyModel400(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestBodyModel400
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEventRequest](src/Addevent/Requests/Events/UpdateEventRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Event](src/Addevent/Models/Event.cs)</code>

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[UpdateEventError](src/Addevent/Errors/UpdateEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RsvpAttendees

> Source: [RsvpAttendees](src/Addevent/Api/RsvpAttendees.cs)

<details>
<summary><code>Task&lt;Attendee&gt; CreateRsvpAttendee(CreateRsvpAttendeeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new RSVP attendee on an existing event.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RsvpAttendees.CreateRsvpAttendee(new CreateRsvpAttendeeRequest
    {
        EventId = "some example string",
        Body = new AttendeeInput(),
    });
    // TODO: Handle 'response' of type Attendee
}
catch (ApiException<CreateRsvpAttendeeError> ex)
{
    if (ex.Error.TryGetInvalidRequestBodyModel400(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestBodyModel400
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRsvpAttendeeRequest](src/Addevent/Requests/RsvpAttendees/CreateRsvpAttendeeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Attendee](src/Addevent/Models/Attendee.cs)</code>

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[CreateRsvpAttendeeError](src/Addevent/Errors/CreateRsvpAttendeeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteRsvpAttendee(DeleteRsvpAttendeeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permenantly deletes an RSVP attendee. It cannot be undone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RsvpAttendees.DeleteRsvpAttendee(new DeleteRsvpAttendeeRequest { AttendeeId = "some example string" });
}
catch (ApiException<DeleteRsvpAttendeeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRsvpAttendeeRequest](src/Addevent/Requests/RsvpAttendees/DeleteRsvpAttendeeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[DeleteRsvpAttendeeError](src/Addevent/Errors/DeleteRsvpAttendeeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Attendee&gt; RetrieveRsvpAttendee(RetrieveRsvpAttendeeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves an RSVP attendee object.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RsvpAttendees.RetrieveRsvpAttendee(new RetrieveRsvpAttendeeRequest
    {
        AttendeeId = "some example string",
    });
    // TODO: Handle 'response' of type Attendee
}
catch (ApiException<RetrieveRsvpAttendeeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveRsvpAttendeeRequest](src/Addevent/Requests/RsvpAttendees/RetrieveRsvpAttendeeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Attendee](src/Addevent/Models/Attendee.cs)</code>

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[RetrieveRsvpAttendeeError](src/Addevent/Errors/RetrieveRsvpAttendeeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AttendeeSearch200&gt; SearchRsvpAttendees(SearchRsvpAttendeesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search for RSVP attendees that have been previously created. Returns a search result object that contains an `rsvps` property that contains an array of up to `page_size` RSVP attendees. If no RSVP attendees match the query, the resulting array will be empty.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RsvpAttendees.SearchRsvpAttendees(new SearchRsvpAttendeesRequest());
    // TODO: Handle 'response' of type AttendeeSearch200
}
catch (ApiException<SearchRsvpAttendeesError> ex)
{
    if (ex.Error.TryGetInvalidQueryParametersSearchRsvpAttendees400(out var error))
    {
        // TODO: Handle 'error' of type InvalidQueryParametersSearchRsvpAttendees400
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchRsvpAttendeesRequest](src/Addevent/Requests/RsvpAttendees/SearchRsvpAttendeesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AttendeeSearch200](src/Addevent/Models/AttendeeSearch200.cs)</code>

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[SearchRsvpAttendeesError](src/Addevent/Errors/SearchRsvpAttendeesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Attendee&gt; UpdateRsvpAttendee(UpdateRsvpAttendeeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an RSVP attendee by setting the values of the parameters passed. Any parameters not provided will be left unchanged. This request accepts mostly the same properties as the RSVP attendee creation call.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RsvpAttendees.UpdateRsvpAttendee(new UpdateRsvpAttendeeRequest
    {
        AttendeeId = "some example string",
        Body = new AttendeeInput(),
    });
    // TODO: Handle 'response' of type Attendee
}
catch (ApiException<UpdateRsvpAttendeeError> ex)
{
    if (ex.Error.TryGetInvalidRequestBodyModel400(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestBodyModel400
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRsvpAttendeeRequest](src/Addevent/Requests/RsvpAttendees/UpdateRsvpAttendeeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Attendee](src/Addevent/Models/Attendee.cs)</code>

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[UpdateRsvpAttendeeError](src/Addevent/Errors/UpdateRsvpAttendeeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Templates

> Source: [Templates](src/Addevent/Api/Templates.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Template&gt;&gt; ListCalendarTemplates(ListCalendarTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of your calendar landing page *or* embeddable calendar templates. The templates are returned sorted by creation date, with the most recent templates appearing first.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Templates.ListCalendarTemplates(new ListCalendarTemplatesRequest());
    // TODO: Handle 'response' of type IReadOnlyList<Template>
}
catch (ApiException<ListCalendarTemplatesError> ex)
{
    if (ex.Error.TryGetInvalidQueryParametersModel400(out var error))
    {
        // TODO: Handle 'error' of type InvalidQueryParametersModel400
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCalendarTemplatesRequest](src/Addevent/Requests/Templates/ListCalendarTemplatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Template](src/Addevent/Models/Template.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[ListCalendarTemplatesError](src/Addevent/Errors/ListCalendarTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Template&gt;&gt; ListEventTemplates(ListEventTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of your event landing page templates. The templates are returned sorted by creation date, with the most recent templates appearing first.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Templates.ListEventTemplates(new ListEventTemplatesRequest());
    // TODO: Handle 'response' of type IReadOnlyList<Template>
}
catch (ApiException<ListEventTemplatesError> ex)
{
    if (ex.Error.TryGetInvalidQueryParametersModel400(out var error))
    {
        // TODO: Handle 'error' of type InvalidQueryParametersModel400
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEventTemplatesRequest](src/Addevent/Requests/Templates/ListEventTemplatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Template](src/Addevent/Models/Template.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[ListEventTemplatesError](src/Addevent/Errors/ListEventTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;RsvpForm&gt;&gt; ListRsvpForms(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of your RSVP forms. The RSVP forms are returned sorted by creation date, with the most recent forms appearing first.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Templates.ListRsvpForms();
    // TODO: Handle 'response' of type IReadOnlyList<RsvpForm>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[RsvpForm](src/Addevent/Models/RsvpForm.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Addevent/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Timezones

> Source: [Timezones](src/Addevent/Api/Timezones.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Timezone&gt;&gt; ListTimezones(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of timezones that are supported by AddEvent. The timezones are returned sorted by their offset from UTC, from negative offsets to positive.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Timezones.ListTimezones();
    // TODO: Handle 'response' of type IReadOnlyList<Timezone>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Timezone](src/Addevent/Models/Timezone.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Addevent/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Addevent/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

