<!-- Generated file — do not edit; regenerated with the SDK. -->

# VpcConnectionApi — operations

Accessor: `client.VpcConnectionApi` · Source: `src/AmazonMsk/Api/VpcConnectionApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateVpcConnection

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVpcConnection(CreateVpcConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateVpcConnectionResponse`
- **Result**: `Task<ApiResult<CreateVpcConnectionResponse, CreateVpcConnectionError>> CreateVpcConnectionAsResult(CreateVpcConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateVpcConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateVpcConnectionRequest` | `src/AmazonMsk/Requests/VpcConnectionApi/CreateVpcConnectionRequest.cs` |
| `V1VpcConnectionRequest` | `src/AmazonMsk/Models/V1VpcConnectionRequest.cs` |
| `CreateVpcConnectionResponse` | `src/AmazonMsk/Models/CreateVpcConnectionResponse.cs` |
| `CreateVpcConnectionError` | `src/AmazonMsk/Errors/CreateVpcConnectionError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### DeleteVpcConnection

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVpcConnection(DeleteVpcConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `DeleteVpcConnectionResponse`
- **Result**: `Task<ApiResult<DeleteVpcConnectionResponse, DeleteVpcConnectionError>> DeleteVpcConnectionAsResult(DeleteVpcConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteVpcConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteVpcConnectionRequest` | `src/AmazonMsk/Requests/VpcConnectionApi/DeleteVpcConnectionRequest.cs` |
| `DeleteVpcConnectionResponse` | `src/AmazonMsk/Models/DeleteVpcConnectionResponse.cs` |
| `DeleteVpcConnectionError` | `src/AmazonMsk/Errors/DeleteVpcConnectionError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### DescribeVpcConnection

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVpcConnection(DescribeVpcConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `DescribeVpcConnectionResponse`
- **Result**: `Task<ApiResult<DescribeVpcConnectionResponse, DescribeVpcConnectionError>> DescribeVpcConnectionAsResult(DescribeVpcConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeVpcConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeVpcConnectionRequest` | `src/AmazonMsk/Requests/VpcConnectionApi/DescribeVpcConnectionRequest.cs` |
| `DescribeVpcConnectionResponse` | `src/AmazonMsk/Models/DescribeVpcConnectionResponse.cs` |
| `DescribeVpcConnectionError` | `src/AmazonMsk/Errors/DescribeVpcConnectionError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### ListVpcConnections2

- **Auth**: `options.Sigv4`
- **Signature**: `ListVpcConnections2(ListVpcConnections2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListVpcConnectionsResponse`
- **Result**: `Task<ApiResult<ListVpcConnectionsResponse, ListVpcConnections2Error>> ListVpcConnections2AsResult(ListVpcConnections2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListVpcConnections2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListVpcConnections2Request` | `src/AmazonMsk/Requests/VpcConnectionApi/ListVpcConnections2Request.cs` |
| `ListVpcConnectionsResponse` | `src/AmazonMsk/Models/ListVpcConnectionsResponse.cs` |
| `ListVpcConnections2Error` | `src/AmazonMsk/Errors/ListVpcConnections2Error.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

