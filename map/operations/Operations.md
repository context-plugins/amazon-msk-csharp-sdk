<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonMsk/Api/Operations.cs` · 15 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeClusterOperation

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeClusterOperation(DescribeClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterOperationArn`
- **Returns**: `DescribeClusterOperationResponse`
- **Result**: `Task<ApiResult<DescribeClusterOperationResponse, DescribeClusterOperationError>> DescribeClusterOperationAsResult(DescribeClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeClusterOperationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeClusterOperationRequest` | `src/AmazonMsk/Requests/Operations/DescribeClusterOperationRequest.cs` |
| `DescribeClusterOperationResponse` | `src/AmazonMsk/Models/DescribeClusterOperationResponse.cs` |
| `DescribeClusterOperationError` | `src/AmazonMsk/Errors/DescribeClusterOperationError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### DescribeClusterOperationV2

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeClusterOperationV2(DescribeClusterOperationV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterOperationArn`
- **Returns**: `DescribeClusterOperationV2Response`
- **Result**: `Task<ApiResult<DescribeClusterOperationV2Response, DescribeClusterOperationV2Error>> DescribeClusterOperationV2AsResult(DescribeClusterOperationV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeClusterOperationV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeClusterOperationV2Request` | `src/AmazonMsk/Requests/Operations/DescribeClusterOperationV2Request.cs` |
| `DescribeClusterOperationV2Response` | `src/AmazonMsk/Models/DescribeClusterOperationV2Response.cs` |
| `DescribeClusterOperationV2Error` | `src/AmazonMsk/Errors/DescribeClusterOperationV2Error.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### DescribeConnectorOperation

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeConnectorOperation(DescribeConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectorOperationArn`
- **Returns**: `DescribeConnectorOperationResponse`
- **Result**: `Task<ApiResult<DescribeConnectorOperationResponse, DescribeConnectorOperationError>> DescribeConnectorOperationAsResult(DescribeConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeConnectorOperationError>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeConnectorOperationRequest` | `src/AmazonMsk/Requests/Operations/DescribeConnectorOperationRequest.cs` |
| `DescribeConnectorOperationResponse` | `src/AmazonMsk/Models/DescribeConnectorOperationResponse.cs` |
| `DescribeConnectorOperationError` | `src/AmazonMsk/Errors/DescribeConnectorOperationError.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

### DescribeTopicPartitions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTopicPartitions(DescribeTopicPartitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`, `TopicName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `DescribeTopicPartitionsResponse`
- **Result**: `Task<ApiResult<DescribeTopicPartitionsResponse, DescribeTopicPartitionsError>> DescribeTopicPartitionsAsResult(DescribeTopicPartitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeTopicPartitionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTopicPartitionsRequest` | `src/AmazonMsk/Requests/Operations/DescribeTopicPartitionsRequest.cs` |
| `DescribeTopicPartitionsResponse` | `src/AmazonMsk/Models/DescribeTopicPartitionsResponse.cs` |
| `DescribeTopicPartitionsError` | `src/AmazonMsk/Errors/DescribeTopicPartitionsError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### ListClientVpcConnections

- **Auth**: `options.Sigv4`
- **Signature**: `ListClientVpcConnections(ListClientVpcConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListClientVpcConnectionsResponse`
- **Result**: `Task<ApiResult<ListClientVpcConnectionsResponse, ListClientVpcConnectionsError>> ListClientVpcConnectionsAsResult(ListClientVpcConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListClientVpcConnectionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListClientVpcConnectionsRequest` | `src/AmazonMsk/Requests/Operations/ListClientVpcConnectionsRequest.cs` |
| `ListClientVpcConnectionsResponse` | `src/AmazonMsk/Models/ListClientVpcConnectionsResponse.cs` |
| `ListClientVpcConnectionsError` | `src/AmazonMsk/Errors/ListClientVpcConnectionsError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### ListClusterOperations2

- **Auth**: `options.Sigv4`
- **Signature**: `ListClusterOperations2(ListClusterOperations2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListClusterOperationsResponse`
- **Result**: `Task<ApiResult<ListClusterOperationsResponse, ListClusterOperations2Error>> ListClusterOperations2AsResult(ListClusterOperations2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListClusterOperations2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListClusterOperations2Request` | `src/AmazonMsk/Requests/Operations/ListClusterOperations2Request.cs` |
| `ListClusterOperationsResponse` | `src/AmazonMsk/Models/ListClusterOperationsResponse.cs` |
| `ListClusterOperations2Error` | `src/AmazonMsk/Errors/ListClusterOperations2Error.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### ListClusterOperationsV2

- **Auth**: `options.Sigv4`
- **Signature**: `ListClusterOperationsV2(ListClusterOperationsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListClusterOperationsV2Response`
- **Result**: `Task<ApiResult<ListClusterOperationsV2Response, ListClusterOperationsV2Error>> ListClusterOperationsV2AsResult(ListClusterOperationsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListClusterOperationsV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListClusterOperationsV2Request` | `src/AmazonMsk/Requests/Operations/ListClusterOperationsV2Request.cs` |
| `ListClusterOperationsV2Response` | `src/AmazonMsk/Models/ListClusterOperationsV2Response.cs` |
| `ListClusterOperationsV2Error` | `src/AmazonMsk/Errors/ListClusterOperationsV2Error.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### ListConnectorOperations

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListConnectorOperations(ListConnectorOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectorArn`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListConnectorOperationsResponse`
- **Result**: `Task<ApiResult<ListConnectorOperationsResponse, ListConnectorOperationsError>> ListConnectorOperationsAsResult(ListConnectorOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListConnectorOperationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConnectorOperationsRequest` | `src/AmazonMsk/Requests/Operations/ListConnectorOperationsRequest.cs` |
| `ListConnectorOperationsResponse` | `src/AmazonMsk/Models/ListConnectorOperationsResponse.cs` |
| `ListConnectorOperationsError` | `src/AmazonMsk/Errors/ListConnectorOperationsError.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

### ListVpcConnections

- **Auth**: `options.Sigv4`
- **Signature**: `ListVpcConnections(ListVpcConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListVpcConnectionsResponse`
- **Result**: `Task<ApiResult<ListVpcConnectionsResponse, ListVpcConnectionsError>> ListVpcConnectionsAsResult(ListVpcConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListVpcConnectionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListVpcConnectionsRequest` | `src/AmazonMsk/Requests/Operations/ListVpcConnectionsRequest.cs` |
| `ListVpcConnectionsResponse` | `src/AmazonMsk/Models/ListVpcConnectionsResponse.cs` |
| `ListVpcConnectionsError` | `src/AmazonMsk/Errors/ListVpcConnectionsError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### PauseConnector

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PauseConnector(PauseConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectorArn`
- **Returns**: `PauseConnectorResponse`
- **Result**: `Task<ApiResult<PauseConnectorResponse, PauseConnectorError>> PauseConnectorAsResult(PauseConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PauseConnectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectConflictException([NotNullWhen(true)] out KafkaconnectConflictException? value)` [409] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PauseConnectorRequest` | `src/AmazonMsk/Requests/Operations/PauseConnectorRequest.cs` |
| `PauseConnectorResponse` | `src/AmazonMsk/Models/PauseConnectorResponse.cs` |
| `PauseConnectorError` | `src/AmazonMsk/Errors/PauseConnectorError.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectConflictException` | `src/AmazonMsk/Models/KafkaconnectConflictException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

### RejectClientVpcConnection

- **Auth**: `options.Sigv4`
- **Signature**: `RejectClientVpcConnection(RejectClientVpcConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, RejectClientVpcConnectionError>> RejectClientVpcConnectionAsResult(RejectClientVpcConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RejectClientVpcConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RejectClientVpcConnectionRequest` | `src/AmazonMsk/Requests/Operations/RejectClientVpcConnectionRequest.cs` |
| `V1ClustersClientVpcConnectionRequest` | `src/AmazonMsk/Models/V1ClustersClientVpcConnectionRequest.cs` |
| `RejectClientVpcConnectionError` | `src/AmazonMsk/Errors/RejectClientVpcConnectionError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### RestartConnector

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RestartConnector(RestartConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectorArn`
- **Query params (wire ← C#)**: `onlyFailedTasks` ← `OnlyFailedTasks`
- **Returns**: `RestartConnectorResponse`
- **Result**: `Task<ApiResult<RestartConnectorResponse, RestartConnectorError>> RestartConnectorAsResult(RestartConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RestartConnectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RestartConnectorRequest` | `src/AmazonMsk/Requests/Operations/RestartConnectorRequest.cs` |
| `RestartConnectorResponse` | `src/AmazonMsk/Models/RestartConnectorResponse.cs` |
| `RestartConnectorError` | `src/AmazonMsk/Errors/RestartConnectorError.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

### ResumeConnector

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ResumeConnector(ResumeConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectorArn`
- **Returns**: `ResumeConnectorResponse`
- **Result**: `Task<ApiResult<ResumeConnectorResponse, ResumeConnectorError>> ResumeConnectorAsResult(ResumeConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResumeConnectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectConflictException([NotNullWhen(true)] out KafkaconnectConflictException? value)` [409] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResumeConnectorRequest` | `src/AmazonMsk/Requests/Operations/ResumeConnectorRequest.cs` |
| `ResumeConnectorResponse` | `src/AmazonMsk/Models/ResumeConnectorResponse.cs` |
| `ResumeConnectorError` | `src/AmazonMsk/Errors/ResumeConnectorError.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectConflictException` | `src/AmazonMsk/Models/KafkaconnectConflictException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

### UpdateRebalancing

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRebalancing(UpdateRebalancingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `UpdateRebalancingResponse`
- **Result**: `Task<ApiResult<UpdateRebalancingResponse, UpdateRebalancingError>> UpdateRebalancingAsResult(UpdateRebalancingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRebalancingError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRebalancingRequest` | `src/AmazonMsk/Requests/Operations/UpdateRebalancingRequest.cs` |
| `V1ClustersRebalancingRequest` | `src/AmazonMsk/Models/V1ClustersRebalancingRequest.cs` |
| `UpdateRebalancingResponse` | `src/AmazonMsk/Models/UpdateRebalancingResponse.cs` |
| `UpdateRebalancingError` | `src/AmazonMsk/Errors/UpdateRebalancingError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### UpdateReplicationInfo

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateReplicationInfo(UpdateReplicationInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ReplicatorArn`
- **Returns**: `UpdateReplicationInfoResponse`
- **Result**: `Task<ApiResult<UpdateReplicationInfoResponse, UpdateReplicationInfoError>> UpdateReplicationInfoAsResult(UpdateReplicationInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateReplicationInfoError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateReplicationInfoRequest` | `src/AmazonMsk/Requests/Operations/UpdateReplicationInfoRequest.cs` |
| `ReplicationV1ReplicatorsReplicationInfoRequest` | `src/AmazonMsk/Models/ReplicationV1ReplicatorsReplicationInfoRequest.cs` |
| `UpdateReplicationInfoResponse` | `src/AmazonMsk/Models/UpdateReplicationInfoResponse.cs` |
| `UpdateReplicationInfoError` | `src/AmazonMsk/Errors/UpdateReplicationInfoError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

