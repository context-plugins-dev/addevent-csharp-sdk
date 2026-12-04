<!-- Generated file — do not edit; regenerated with the SDK. -->

# RsvpAttendees — operations

Accessor: `client.RsvpAttendees` · Source: `src/Addevent/Api/RsvpAttendees.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRsvpAttendee

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateRsvpAttendee(CreateRsvpAttendeeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`, `Body`
- **Returns**: `Attendee`
- **Error**: `ApiException<CreateRsvpAttendeeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestBodyModel400([NotNullWhen(true)] out InvalidRequestBodyModel400? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRsvpAttendeeRequest` | `src/Addevent/Requests/RsvpAttendees/CreateRsvpAttendeeRequest.cs` |
| `AttendeeInput` | `src/Addevent/Models/AttendeeInput.cs` |
| `Attendee` | `src/Addevent/Models/Attendee.cs` |
| `CreateRsvpAttendeeError` | `src/Addevent/Errors/CreateRsvpAttendeeError.cs` |
| `InvalidRequestBodyModel400` | `src/Addevent/Models/InvalidRequestBodyModel400.cs` |

### DeleteRsvpAttendee

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteRsvpAttendee(DeleteRsvpAttendeeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AttendeeId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteRsvpAttendeeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRsvpAttendeeRequest` | `src/Addevent/Requests/RsvpAttendees/DeleteRsvpAttendeeRequest.cs` |
| `DeleteRsvpAttendeeError` | `src/Addevent/Errors/DeleteRsvpAttendeeError.cs` |

### RetrieveRsvpAttendee

- **Auth**: `options.BearerAuth`
- **Signature**: `RetrieveRsvpAttendee(RetrieveRsvpAttendeeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AttendeeId`
- **Returns**: `Attendee`
- **Error**: `ApiException<RetrieveRsvpAttendeeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveRsvpAttendeeRequest` | `src/Addevent/Requests/RsvpAttendees/RetrieveRsvpAttendeeRequest.cs` |
| `Attendee` | `src/Addevent/Models/Attendee.cs` |
| `RetrieveRsvpAttendeeError` | `src/Addevent/Errors/RetrieveRsvpAttendeeError.cs` |

### SearchRsvpAttendees

- **Auth**: `options.BearerAuth`
- **Signature**: `SearchRsvpAttendees(SearchRsvpAttendeesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `calendar_ids` ← `CalendarIds` (comma-separated), `event_ids` ← `EventIds` (comma-separated), `attending` ← `Attending`, `page` ← `Page`, `page_size` ← `PageSize`, `sort_by` ← `SortBy`, `sort_order` ← `SortOrder`
- **Returns**: `AttendeeSearch200`
- **Error**: `ApiException<SearchRsvpAttendeesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidQueryParametersSearchRsvpAttendees400([NotNullWhen(true)] out InvalidQueryParametersSearchRsvpAttendees400? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchRsvpAttendeesRequest` | `src/Addevent/Requests/RsvpAttendees/SearchRsvpAttendeesRequest.cs` |
| `AttendingSearchRsvpAttendees` | `src/Addevent/Models/Enums/AttendingSearchRsvpAttendees.cs` |
| `SortByCalendarAndEventRsvpAttendeesApi` | `src/Addevent/Models/Enums/SortByCalendarAndEventRsvpAttendeesApi.cs` |
| `SortOrder` | `src/Addevent/Models/Enums/SortOrder.cs` |
| `AttendeeSearch200` | `src/Addevent/Models/AttendeeSearch200.cs` |
| `SearchRsvpAttendeesError` | `src/Addevent/Errors/SearchRsvpAttendeesError.cs` |
| `InvalidQueryParametersSearchRsvpAttendees400` | `src/Addevent/Models/InvalidQueryParametersSearchRsvpAttendees400.cs` |

### UpdateRsvpAttendee

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateRsvpAttendee(UpdateRsvpAttendeeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AttendeeId`, `Body`
- **Returns**: `Attendee`
- **Error**: `ApiException<UpdateRsvpAttendeeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestBodyModel400([NotNullWhen(true)] out InvalidRequestBodyModel400? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRsvpAttendeeRequest` | `src/Addevent/Requests/RsvpAttendees/UpdateRsvpAttendeeRequest.cs` |
| `AttendeeInput` | `src/Addevent/Models/AttendeeInput.cs` |
| `Attendee` | `src/Addevent/Models/Attendee.cs` |
| `UpdateRsvpAttendeeError` | `src/Addevent/Errors/UpdateRsvpAttendeeError.cs` |
| `InvalidRequestBodyModel400` | `src/Addevent/Models/InvalidRequestBodyModel400.cs` |

