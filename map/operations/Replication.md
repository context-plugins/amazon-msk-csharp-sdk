<!-- Generated file — do not edit; regenerated with the SDK. -->

# Replication — operations

Accessor: `client.Replication` · Source: `src/AmazonMsk/Api/Replication.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateReplicator

- **Auth**: `options.Sigv4`
- **Signature**: `CreateReplicator(CreateReplicatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateReplicatorResponse`
- **Result**: `Task<ApiResult<CreateReplicatorResponse, CreateReplicatorError>> CreateReplicatorAsResult(CreateReplicatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateReplicatorError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReplicatorRequest` | `src/AmazonMsk/Requests/Replication/CreateReplicatorRequest.cs` |
| `ReplicationV1ReplicatorsRequest` | `src/AmazonMsk/Models/ReplicationV1ReplicatorsRequest.cs` |
| `CreateReplicatorResponse` | `src/AmazonMsk/Models/CreateReplicatorResponse.cs` |
| `CreateReplicatorError` | `src/AmazonMsk/Errors/CreateReplicatorError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMsk/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### DeleteReplicator

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteReplicator(DeleteReplicatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ReplicatorArn`
- **Query params (wire ← C#)**: `currentVersion` ← `CurrentVersion`
- **Returns**: `DeleteReplicatorResponse`
- **Result**: `Task<ApiResult<DeleteReplicatorResponse, DeleteReplicatorError>> DeleteReplicatorAsResult(DeleteReplicatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteReplicatorError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteReplicatorRequest` | `src/AmazonMsk/Requests/Replication/DeleteReplicatorRequest.cs` |
| `DeleteReplicatorResponse` | `src/AmazonMsk/Models/DeleteReplicatorResponse.cs` |
| `DeleteReplicatorError` | `src/AmazonMsk/Errors/DeleteReplicatorError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### DescribeReplicator

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReplicator(DescribeReplicatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ReplicatorArn`
- **Returns**: `DescribeReplicatorResponse`
- **Result**: `Task<ApiResult<DescribeReplicatorResponse, DescribeReplicatorError>> DescribeReplicatorAsResult(DescribeReplicatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReplicatorError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReplicatorRequest` | `src/AmazonMsk/Requests/Replication/DescribeReplicatorRequest.cs` |
| `DescribeReplicatorResponse` | `src/AmazonMsk/Models/DescribeReplicatorResponse.cs` |
| `DescribeReplicatorError` | `src/AmazonMsk/Errors/DescribeReplicatorError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### ListReplicators

- **Auth**: `options.Sigv4`
- **Signature**: `ListReplicators(ListReplicatorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `replicatorNameFilter` ← `ReplicatorNameFilter`
- **Returns**: `ListReplicatorsResponse`
- **Result**: `Task<ApiResult<ListReplicatorsResponse, ListReplicatorsError>> ListReplicatorsAsResult(ListReplicatorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListReplicatorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReplicatorsRequest` | `src/AmazonMsk/Requests/Replication/ListReplicatorsRequest.cs` |
| `ListReplicatorsResponse` | `src/AmazonMsk/Models/ListReplicatorsResponse.cs` |
| `ListReplicatorsError` | `src/AmazonMsk/Errors/ListReplicatorsError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

