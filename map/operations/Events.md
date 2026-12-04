<!-- Generated file — do not edit; regenerated with the SDK. -->

# Events — operations

Accessor: `client.Events` · Source: `src/Addevent/Api/Events.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEvent

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateEvent(CreateEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Event`
- **Error**: `ApiException<CreateEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestBodyModel400([NotNullWhen(true)] out InvalidRequestBodyModel400? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEventRequest` | `src/Addevent/Requests/Events/CreateEventRequest.cs` |
| `EventInput` | `src/Addevent/Models/EventInput.cs` |
| `Event` | `src/Addevent/Models/Event.cs` |
| `CreateEventError` | `src/Addevent/Errors/CreateEventError.cs` |
| `InvalidRequestBodyModel400` | `src/Addevent/Models/InvalidRequestBodyModel400.cs` |

### DeleteEvent

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteEvent(DeleteEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEventRequest` | `src/Addevent/Requests/Events/DeleteEventRequest.cs` |
| `DeleteEventError` | `src/Addevent/Errors/DeleteEventError.cs` |

### RetrieveEvent

- **Auth**: `options.BearerAuth`
- **Signature**: `RetrieveEvent(RetrieveEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`
- **Returns**: `Event`
- **Error**: `ApiException<RetrieveEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveEventRequest` | `src/Addevent/Requests/Events/RetrieveEventRequest.cs` |
| `Event` | `src/Addevent/Models/Event.cs` |
| `RetrieveEventError` | `src/Addevent/Errors/RetrieveEventError.cs` |

### SearchEvents

- **Auth**: `options.BearerAuth`
- **Signature**: `SearchEvents(SearchEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `calendar_ids` ← `CalendarIds` (comma-separated), `event_ids` ← `EventIds` (comma-separated), `datetime_min` ← `DatetimeMin`, `datetime_max` ← `DatetimeMax`, `search` ← `Search`, `custom_data_key` ← `CustomDataKey`, `custom_data_value` ← `CustomDataValue`, `page` ← `Page`, `page_size` ← `PageSize`, `sort_by` ← `SortBy`, `sort_order` ← `SortOrder`
- **Returns**: `EventSearch200`
- **Error**: `ApiException<SearchEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidQueryParametersSearchEvents400([NotNullWhen(true)] out InvalidQueryParametersSearchEvents400? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchEventsRequest` | `src/Addevent/Requests/Events/SearchEventsRequest.cs` |
| `SortByCalendarAndEventEventsApi` | `src/Addevent/Models/Enums/SortByCalendarAndEventEventsApi.cs` |
| `SortOrder` | `src/Addevent/Models/Enums/SortOrder.cs` |
| `EventSearch200` | `src/Addevent/Models/EventSearch200.cs` |
| `SearchEventsError` | `src/Addevent/Errors/SearchEventsError.cs` |
| `InvalidQueryParametersSearchEvents400` | `src/Addevent/Models/InvalidQueryParametersSearchEvents400.cs` |

### UpdateEvent

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateEvent(UpdateEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `Body`
- **Returns**: `Event`
- **Error**: `ApiException<UpdateEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestBodyModel400([NotNullWhen(true)] out InvalidRequestBodyModel400? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEventRequest` | `src/Addevent/Requests/Events/UpdateEventRequest.cs` |
| `EventInputUpdate` | `src/Addevent/Models/EventInputUpdate.cs` |
| `Event` | `src/Addevent/Models/Event.cs` |
| `UpdateEventError` | `src/Addevent/Errors/UpdateEventError.cs` |
| `InvalidRequestBodyModel400` | `src/Addevent/Models/InvalidRequestBodyModel400.cs` |

