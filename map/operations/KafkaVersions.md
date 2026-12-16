<!-- Generated file — do not edit; regenerated with the SDK. -->

# KafkaVersions — operations

Accessor: `client.KafkaVersions` · Source: `src/AmazonMsk/Api/KafkaVersions.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListKafkaVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListKafkaVersions(ListKafkaVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListKafkaVersionsResponse`
- **Result**: `Task<ApiResult<ListKafkaVersionsResponse, ListKafkaVersionsError>> ListKafkaVersionsAsResult(ListKafkaVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListKafkaVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListKafkaVersionsRequest` | `src/AmazonMsk/Requests/KafkaVersions/ListKafkaVersionsRequest.cs` |
| `ListKafkaVersionsResponse` | `src/AmazonMsk/Models/ListKafkaVersionsResponse.cs` |
| `ListKafkaVersionsError` | `src/AmazonMsk/Errors/ListKafkaVersionsError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

