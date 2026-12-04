<!-- Generated file — do not edit; regenerated with the SDK. -->

# CalendarSubscribers — operations

Accessor: `client.CalendarSubscribers` · Source: `src/Addevent/Api/CalendarSubscribers.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteCalendarSubscriber

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteCalendarSubscriber(DeleteCalendarSubscriberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriberId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteCalendarSubscriberError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCalendarSubscriberRequest` | `src/Addevent/Requests/CalendarSubscribers/DeleteCalendarSubscriberRequest.cs` |
| `DeleteCalendarSubscriberError` | `src/Addevent/Errors/DeleteCalendarSubscriberError.cs` |

### RetrieveCalendarSubscriber

- **Auth**: `options.BearerAuth`
- **Signature**: `RetrieveCalendarSubscriber(RetrieveCalendarSubscriberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriberId`
- **Returns**: `Subscriber`
- **Error**: `ApiException<RetrieveCalendarSubscriberError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveCalendarSubscriberRequest` | `src/Addevent/Requests/CalendarSubscribers/RetrieveCalendarSubscriberRequest.cs` |
| `Subscriber` | `src/Addevent/Models/Subscriber.cs` |
| `RetrieveCalendarSubscriberError` | `src/Addevent/Errors/RetrieveCalendarSubscriberError.cs` |

### SearchCalendarSubscribers

- **Auth**: `options.BearerAuth`
- **Signature**: `SearchCalendarSubscribers(SearchCalendarSubscribersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `calendar_ids` ← `CalendarIds` (comma-separated), `status` ← `Status`, `page` ← `Page`, `page_size` ← `PageSize`, `sort_by` ← `SortBy`, `sort_order` ← `SortOrder`
- **Returns**: `SubscriberSearch200`
- **Error**: `ApiException<SearchCalendarSubscribersError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidQueryParametersSearchCalendarSubscribers400([NotNullWhen(true)] out InvalidQueryParametersSearchCalendarSubscribers400? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchCalendarSubscribersRequest` | `src/Addevent/Requests/CalendarSubscribers/SearchCalendarSubscribersRequest.cs` |
| `Status` | `src/Addevent/Models/Enums/Status.cs` |
| `SortBy` | `src/Addevent/Models/Enums/SortBy.cs` |
| `SortOrder` | `src/Addevent/Models/Enums/SortOrder.cs` |
| `SubscriberSearch200` | `src/Addevent/Models/SubscriberSearch200.cs` |
| `SearchCalendarSubscribersError` | `src/Addevent/Errors/SearchCalendarSubscribersError.cs` |
| `InvalidQueryParametersSearchCalendarSubscribers400` | `src/Addevent/Models/InvalidQueryParametersSearchCalendarSubscribers400.cs` |

