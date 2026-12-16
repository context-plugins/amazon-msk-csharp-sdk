<!-- Generated file — do not edit; regenerated with the SDK. -->

# WorkerConfigurations — operations

Accessor: `client.WorkerConfigurations` · Source: `src/AmazonMsk/Api/WorkerConfigurations.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWorkerConfiguration

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateWorkerConfiguration(CreateWorkerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateWorkerConfigurationResponse`
- **Result**: `Task<ApiResult<CreateWorkerConfigurationResponse, CreateWorkerConfigurationError>> CreateWorkerConfigurationAsResult(CreateWorkerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateWorkerConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectConflictException([NotNullWhen(true)] out KafkaconnectConflictException? value)` [409] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWorkerConfigurationRequest` | `src/AmazonMsk/Requests/WorkerConfigurations/CreateWorkerConfigurationRequest.cs` |
| `V1WorkerConfigurationsRequest` | `src/AmazonMsk/Models/V1WorkerConfigurationsRequest.cs` |
| `CreateWorkerConfigurationResponse` | `src/AmazonMsk/Models/CreateWorkerConfigurationResponse.cs` |
| `CreateWorkerConfigurationError` | `src/AmazonMsk/Errors/CreateWorkerConfigurationError.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectConflictException` | `src/AmazonMsk/Models/KafkaconnectConflictException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

### DeleteWorkerConfiguration

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteWorkerConfiguration(DeleteWorkerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkerConfigurationArn`
- **Returns**: `DeleteWorkerConfigurationResponse`
- **Result**: `Task<ApiResult<DeleteWorkerConfigurationResponse, DeleteWorkerConfigurationError>> DeleteWorkerConfigurationAsResult(DeleteWorkerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteWorkerConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWorkerConfigurationRequest` | `src/AmazonMsk/Requests/WorkerConfigurations/DeleteWorkerConfigurationRequest.cs` |
| `DeleteWorkerConfigurationResponse` | `src/AmazonMsk/Models/DeleteWorkerConfigurationResponse.cs` |
| `DeleteWorkerConfigurationError` | `src/AmazonMsk/Errors/DeleteWorkerConfigurationError.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

### DescribeWorkerConfiguration

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeWorkerConfiguration(DescribeWorkerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkerConfigurationArn`
- **Returns**: `DescribeWorkerConfigurationResponse`
- **Result**: `Task<ApiResult<DescribeWorkerConfigurationResponse, DescribeWorkerConfigurationError>> DescribeWorkerConfigurationAsResult(DescribeWorkerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeWorkerConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeWorkerConfigurationRequest` | `src/AmazonMsk/Requests/WorkerConfigurations/DescribeWorkerConfigurationRequest.cs` |
| `DescribeWorkerConfigurationResponse` | `src/AmazonMsk/Models/DescribeWorkerConfigurationResponse.cs` |
| `DescribeWorkerConfigurationError` | `src/AmazonMsk/Errors/DescribeWorkerConfigurationError.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

### ListWorkerConfigurations

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListWorkerConfigurations(ListWorkerConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `namePrefix` ← `NamePrefix`
- **Returns**: `ListWorkerConfigurationsResponse`
- **Result**: `Task<ApiResult<ListWorkerConfigurationsResponse, ListWorkerConfigurationsError>> ListWorkerConfigurationsAsResult(ListWorkerConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWorkerConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWorkerConfigurationsRequest` | `src/AmazonMsk/Requests/WorkerConfigurations/ListWorkerConfigurationsRequest.cs` |
| `ListWorkerConfigurationsResponse` | `src/AmazonMsk/Models/ListWorkerConfigurationsResponse.cs` |
| `ListWorkerConfigurationsError` | `src/AmazonMsk/Errors/ListWorkerConfigurationsError.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

