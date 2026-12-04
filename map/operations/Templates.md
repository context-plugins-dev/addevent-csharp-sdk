<!-- Generated file — do not edit; regenerated with the SDK. -->

# Templates — operations

Accessor: `client.Templates` · Source: `src/Addevent/Api/Templates.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListCalendarTemplates

- **Auth**: `options.BearerAuth`
- **Signature**: `ListCalendarTemplates(ListCalendarTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `type` ← `Type`
- **Returns**: `IReadOnlyList<Template>`
- **Error**: `ApiException<ListCalendarTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidQueryParametersModel400([NotNullWhen(true)] out InvalidQueryParametersModel400? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCalendarTemplatesRequest` | `src/Addevent/Requests/Templates/ListCalendarTemplatesRequest.cs` |
| `TypeEnum` | `src/Addevent/Models/Enums/TypeEnum.cs` |
| `Template` | `src/Addevent/Models/Template.cs` |
| `ListCalendarTemplatesError` | `src/Addevent/Errors/ListCalendarTemplatesError.cs` |
| `InvalidQueryParametersModel400` | `src/Addevent/Models/InvalidQueryParametersModel400.cs` |

### ListEventTemplates

- **Auth**: `options.BearerAuth`
- **Signature**: `ListEventTemplates(ListEventTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `type` ← `Type`
- **Returns**: `IReadOnlyList<Template>`
- **Error**: `ApiException<ListEventTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidQueryParametersModel400([NotNullWhen(true)] out InvalidQueryParametersModel400? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEventTemplatesRequest` | `src/Addevent/Requests/Templates/ListEventTemplatesRequest.cs` |
| `TypeListEventTemplates` | `src/Addevent/Models/Enums/TypeListEventTemplates.cs` |
| `Template` | `src/Addevent/Models/Template.cs` |
| `ListEventTemplatesError` | `src/Addevent/Errors/ListEventTemplatesError.cs` |
| `InvalidQueryParametersModel400` | `src/Addevent/Models/InvalidQueryParametersModel400.cs` |

### ListRsvpForms

- **Auth**: `options.BearerAuth`
- **Signature**: `ListRsvpForms(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<RsvpForm>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RsvpForm` | `src/Addevent/Models/RsvpForm.cs` |

