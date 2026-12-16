<!-- Generated file — do not edit; regenerated with the SDK. -->

# CompatibleKafkaVersions — operations

Accessor: `client.CompatibleKafkaVersions` · Source: `src/AmazonMsk/Api/CompatibleKafkaVersions.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCompatibleKafkaVersions

- **Auth**: `options.Sigv4`
- **Signature**: `GetCompatibleKafkaVersions(GetCompatibleKafkaVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `clusterArn` ← `ClusterArn`
- **Returns**: `GetCompatibleKafkaVersionsResponse`
- **Result**: `Task<ApiResult<GetCompatibleKafkaVersionsResponse, GetCompatibleKafkaVersionsError>> GetCompatibleKafkaVersionsAsResult(GetCompatibleKafkaVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCompatibleKafkaVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCompatibleKafkaVersionsRequest` | `src/AmazonMsk/Requests/CompatibleKafkaVersions/GetCompatibleKafkaVersionsRequest.cs` |
| `GetCompatibleKafkaVersionsResponse` | `src/AmazonMsk/Models/GetCompatibleKafkaVersionsResponse.cs` |
| `GetCompatibleKafkaVersionsError` | `src/AmazonMsk/Errors/GetCompatibleKafkaVersionsError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

