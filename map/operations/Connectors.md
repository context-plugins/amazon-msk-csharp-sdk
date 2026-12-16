<!-- Generated file — do not edit; regenerated with the SDK. -->

# Connectors — operations

Accessor: `client.Connectors` · Source: `src/AmazonMsk/Api/Connectors.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConnector

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateConnector(CreateConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateConnectorResponse`
- **Result**: `Task<ApiResult<CreateConnectorResponse, CreateConnectorError>> CreateConnectorAsResult(CreateConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateConnectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectConflictException([NotNullWhen(true)] out KafkaconnectConflictException? value)` [409] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConnectorRequest` | `src/AmazonMsk/Requests/Connectors/CreateConnectorRequest.cs` |
| `V1ConnectorsRequest` | `src/AmazonMsk/Models/V1ConnectorsRequest.cs` |
| `CreateConnectorResponse` | `src/AmazonMsk/Models/CreateConnectorResponse.cs` |
| `CreateConnectorError` | `src/AmazonMsk/Errors/CreateConnectorError.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectConflictException` | `src/AmazonMsk/Models/KafkaconnectConflictException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

### DeleteConnector

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConnector(DeleteConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectorArn`
- **Query params (wire ← C#)**: `currentVersion` ← `CurrentVersion`
- **Returns**: `DeleteConnectorResponse`
- **Result**: `Task<ApiResult<DeleteConnectorResponse, DeleteConnectorError>> DeleteConnectorAsResult(DeleteConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteConnectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConnectorRequest` | `src/AmazonMsk/Requests/Connectors/DeleteConnectorRequest.cs` |
| `DeleteConnectorResponse` | `src/AmazonMsk/Models/DeleteConnectorResponse.cs` |
| `DeleteConnectorError` | `src/AmazonMsk/Errors/DeleteConnectorError.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

### DescribeConnector

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeConnector(DescribeConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectorArn`
- **Returns**: `DescribeConnectorResponse`
- **Result**: `Task<ApiResult<DescribeConnectorResponse, DescribeConnectorError>> DescribeConnectorAsResult(DescribeConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeConnectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeConnectorRequest` | `src/AmazonMsk/Requests/Connectors/DescribeConnectorRequest.cs` |
| `DescribeConnectorResponse` | `src/AmazonMsk/Models/DescribeConnectorResponse.cs` |
| `DescribeConnectorError` | `src/AmazonMsk/Errors/DescribeConnectorError.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

### ListConnectors

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListConnectors(ListConnectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `connectorNamePrefix` ← `ConnectorNamePrefix`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListConnectorsResponse`
- **Result**: `Task<ApiResult<ListConnectorsResponse, ListConnectorsError>> ListConnectorsAsResult(ListConnectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListConnectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConnectorsRequest` | `src/AmazonMsk/Requests/Connectors/ListConnectorsRequest.cs` |
| `ListConnectorsResponse` | `src/AmazonMsk/Models/ListConnectorsResponse.cs` |
| `ListConnectorsError` | `src/AmazonMsk/Errors/ListConnectorsError.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

### UpdateConnector

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConnector(UpdateConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectorArn`, `CurrentVersion`
- **Query params (wire ← C#)**: `currentVersion` ← `CurrentVersion`
- **Returns**: `UpdateConnectorResponse`
- **Result**: `Task<ApiResult<UpdateConnectorResponse, UpdateConnectorError>> UpdateConnectorAsResult(UpdateConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateConnectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConnectorRequest` | `src/AmazonMsk/Requests/Connectors/UpdateConnectorRequest.cs` |
| `V1ConnectorsRequestUpdateConnector` | `src/AmazonMsk/Models/V1ConnectorsRequestUpdateConnector.cs` |
| `UpdateConnectorResponse` | `src/AmazonMsk/Models/UpdateConnectorResponse.cs` |
| `UpdateConnectorError` | `src/AmazonMsk/Errors/UpdateConnectorError.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

