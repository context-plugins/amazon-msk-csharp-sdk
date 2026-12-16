<!-- Generated file — do not edit; regenerated with the SDK. -->

# CustomPlugins — operations

Accessor: `client.CustomPlugins` · Source: `src/AmazonMsk/Api/CustomPlugins.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCustomPlugin

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateCustomPlugin(CreateCustomPluginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateCustomPluginResponse`
- **Result**: `Task<ApiResult<CreateCustomPluginResponse, CreateCustomPluginError>> CreateCustomPluginAsResult(CreateCustomPluginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCustomPluginError>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectConflictException([NotNullWhen(true)] out KafkaconnectConflictException? value)` [409] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCustomPluginRequest` | `src/AmazonMsk/Requests/CustomPlugins/CreateCustomPluginRequest.cs` |
| `V1CustomPluginsRequest` | `src/AmazonMsk/Models/V1CustomPluginsRequest.cs` |
| `CreateCustomPluginResponse` | `src/AmazonMsk/Models/CreateCustomPluginResponse.cs` |
| `CreateCustomPluginError` | `src/AmazonMsk/Errors/CreateCustomPluginError.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectConflictException` | `src/AmazonMsk/Models/KafkaconnectConflictException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

### DeleteCustomPlugin

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCustomPlugin(DeleteCustomPluginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomPluginArn`
- **Returns**: `DeleteCustomPluginResponse`
- **Result**: `Task<ApiResult<DeleteCustomPluginResponse, DeleteCustomPluginError>> DeleteCustomPluginAsResult(DeleteCustomPluginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCustomPluginError>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCustomPluginRequest` | `src/AmazonMsk/Requests/CustomPlugins/DeleteCustomPluginRequest.cs` |
| `DeleteCustomPluginResponse` | `src/AmazonMsk/Models/DeleteCustomPluginResponse.cs` |
| `DeleteCustomPluginError` | `src/AmazonMsk/Errors/DeleteCustomPluginError.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

### DescribeCustomPlugin

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCustomPlugin(DescribeCustomPluginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomPluginArn`
- **Returns**: `DescribeCustomPluginResponse`
- **Result**: `Task<ApiResult<DescribeCustomPluginResponse, DescribeCustomPluginError>> DescribeCustomPluginAsResult(DescribeCustomPluginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCustomPluginError>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCustomPluginRequest` | `src/AmazonMsk/Requests/CustomPlugins/DescribeCustomPluginRequest.cs` |
| `DescribeCustomPluginResponse` | `src/AmazonMsk/Models/DescribeCustomPluginResponse.cs` |
| `DescribeCustomPluginError` | `src/AmazonMsk/Errors/DescribeCustomPluginError.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

### ListCustomPlugins

- **Server group**: `DefaultManagedStreamingForKafkaConnectorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListCustomPlugins(ListCustomPluginsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `namePrefix` ← `NamePrefix`
- **Returns**: `ListCustomPluginsResponse`
- **Result**: `Task<ApiResult<ListCustomPluginsResponse, ListCustomPluginsError>> ListCustomPluginsAsResult(ListCustomPluginsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCustomPluginsError>` — **Case A (typed)**
- **Error accessors**: `TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value)` [400] · `TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value)` [401] · `TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value)` [403] · `TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value)` [404] · `TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value)` [429] · `TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value)` [500] · `TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCustomPluginsRequest` | `src/AmazonMsk/Requests/CustomPlugins/ListCustomPluginsRequest.cs` |
| `ListCustomPluginsResponse` | `src/AmazonMsk/Models/ListCustomPluginsResponse.cs` |
| `ListCustomPluginsError` | `src/AmazonMsk/Errors/ListCustomPluginsError.cs` |
| `KafkaconnectBadRequestException` | `src/AmazonMsk/Models/KafkaconnectBadRequestException.cs` |
| `KafkaconnectUnauthorizedException` | `src/AmazonMsk/Models/KafkaconnectUnauthorizedException.cs` |
| `KafkaconnectForbiddenException` | `src/AmazonMsk/Models/KafkaconnectForbiddenException.cs` |
| `KafkaconnectNotFoundException` | `src/AmazonMsk/Models/KafkaconnectNotFoundException.cs` |
| `KafkaconnectTooManyRequestsException` | `src/AmazonMsk/Models/KafkaconnectTooManyRequestsException.cs` |
| `KafkaconnectInternalServerErrorException` | `src/AmazonMsk/Models/KafkaconnectInternalServerErrorException.cs` |
| `KafkaconnectServiceUnavailableException` | `src/AmazonMsk/Models/KafkaconnectServiceUnavailableException.cs` |

