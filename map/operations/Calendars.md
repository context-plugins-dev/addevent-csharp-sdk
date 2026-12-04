<!-- Generated file — do not edit; regenerated with the SDK. -->

# Calendars — operations

Accessor: `client.Calendars` · Source: `src/Addevent/Api/Calendars.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCalendar

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateCalendar(CreateCalendarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Calendar`
- **Error**: `ApiException<CreateCalendarError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestBodyModel400([NotNullWhen(true)] out InvalidRequestBodyModel400? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCalendarRequest` | `src/Addevent/Requests/Calendars/CreateCalendarRequest.cs` |
| `CalendarInput` | `src/Addevent/Models/CalendarInput.cs` |
| `Calendar` | `src/Addevent/Models/Calendar.cs` |
| `CreateCalendarError` | `src/Addevent/Errors/CreateCalendarError.cs` |
| `InvalidRequestBodyModel400` | `src/Addevent/Models/InvalidRequestBodyModel400.cs` |

### DeleteCalendar

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteCalendar(DeleteCalendarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CalendarId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteCalendarError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCalendarRequest` | `src/Addevent/Requests/Calendars/DeleteCalendarRequest.cs` |
| `DeleteCalendarError` | `src/Addevent/Errors/DeleteCalendarError.cs` |

### RetrieveCalendar

- **Auth**: `options.BearerAuth`
- **Signature**: `RetrieveCalendar(RetrieveCalendarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CalendarId`
- **Returns**: `Calendar`
- **Error**: `ApiException<RetrieveCalendarError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveCalendarRequest` | `src/Addevent/Requests/Calendars/RetrieveCalendarRequest.cs` |
| `Calendar` | `src/Addevent/Models/Calendar.cs` |
| `RetrieveCalendarError` | `src/Addevent/Errors/RetrieveCalendarError.cs` |

### SearchCalendars

- **Auth**: `options.BearerAuth`
- **Signature**: `SearchCalendars(SearchCalendarsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `calendar_ids` ← `CalendarIds` (comma-separated), `page` ← `Page`, `page_size` ← `PageSize`, `sort_by` ← `SortBy`, `sort_order` ← `SortOrder`
- **Returns**: `CalendarSearch200`
- **Error**: `ApiException<SearchCalendarsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidQueryParametersSearchCalendars400([NotNullWhen(true)] out InvalidQueryParametersSearchCalendars400? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchCalendarsRequest` | `src/Addevent/Requests/Calendars/SearchCalendarsRequest.cs` |
| `SortByCalendarAndEventCalendarsApi` | `src/Addevent/Models/Enums/SortByCalendarAndEventCalendarsApi.cs` |
| `SortOrder` | `src/Addevent/Models/Enums/SortOrder.cs` |
| `CalendarSearch200` | `src/Addevent/Models/CalendarSearch200.cs` |
| `SearchCalendarsError` | `src/Addevent/Errors/SearchCalendarsError.cs` |
| `InvalidQueryParametersSearchCalendars400` | `src/Addevent/Models/InvalidQueryParametersSearchCalendars400.cs` |

### UpdateCalendar

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateCalendar(UpdateCalendarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CalendarId`, `Body`
- **Returns**: `Calendar`
- **Error**: `ApiException<UpdateCalendarError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestBodyModel400([NotNullWhen(true)] out InvalidRequestBodyModel400? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCalendarRequest` | `src/Addevent/Requests/Calendars/UpdateCalendarRequest.cs` |
| `CalendarInput` | `src/Addevent/Models/CalendarInput.cs` |
| `Calendar` | `src/Addevent/Models/Calendar.cs` |
| `UpdateCalendarError` | `src/Addevent/Errors/UpdateCalendarError.cs` |
| `InvalidRequestBodyModel400` | `src/Addevent/Models/InvalidRequestBodyModel400.cs` |

