<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonMsk/Api/Tags.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListTagsForResourceResponse`
- **Result**: `Task<ApiResult<ListTagsForResourceResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonMsk/Requests/Tags/ListTagsForResourceRequest.cs` |
| `ListTagsForResourceResponse` | `src/AmazonMsk/Models/ListTagsForResourceResponse.cs` |
| `ListTagsForResourceError` | `src/AmazonMsk/Errors/ListTagsForResourceError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### ListTagsForResource1

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource1(ListTagsForResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `KafkaconnectListTagsForResourceResponse`
- **Result**: `Task<ApiResult<KafkaconnectListTagsForResourceResponse, ListTagsForResource1Error>> ListTagsForResource1AsResult(ListTagsForResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResource1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResource1Request` | `src/AmazonMsk/Requests/Tags/ListTagsForResource1Request.cs` |
| `KafkaconnectListTagsForResourceResponse` | `src/AmazonMsk/Models/KafkaconnectListTagsForResourceResponse.cs` |
| `ListTagsForResource1Error` | `src/AmazonMsk/Errors/ListTagsForResource1Error.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, TagResourceError>> TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonMsk/Requests/Tags/TagResourceRequest.cs` |
| `V1TagsRequest` | `src/AmazonMsk/Models/V1TagsRequest.cs` |
| `TagResourceError` | `src/AmazonMsk/Errors/TagResourceError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### TagResource1

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `TagResource1(TagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, TagResource1Error>> TagResource1AsResult(TagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResource1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectConflictException([NotNullWhen(true)] out KafkaconnectConflictException? value)` [409] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResource1Request` | `src/AmazonMsk/Requests/Tags/TagResource1Request.cs` |
| `V1TagsRequestTagResource` | `src/AmazonMsk/Models/V1TagsRequestTagResource.cs` |
| `TagResource1Error` | `src/AmazonMsk/Errors/TagResource1Error.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectConflictException` | `src/AmazonMsk/Models/KafkaconnectConflictException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UntagResourceError>> UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonMsk/Requests/Tags/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonMsk/Errors/UntagResourceError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### UntagResource1

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource1(UntagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UntagResource1Error>> UntagResource1AsResult(UntagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResource1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResource1Request` | `src/AmazonMsk/Requests/Tags/UntagResource1Request.cs` |
| `UntagResource1Error` | `src/AmazonMsk/Errors/UntagResource1Error.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

