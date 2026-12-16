<!-- Generated file — do not edit; regenerated with the SDK. -->

# Configurations — operations

Accessor: `client.Configurations` · Source: `src/AmazonMsk/Api/Configurations.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateConfiguration(CreateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateConfigurationResponse`
- **Result**: `Task<ApiResult<CreateConfigurationResponse, CreateConfigurationError>> CreateConfigurationAsResult(CreateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConfigurationRequest` | `src/AmazonMsk/Requests/Configurations/CreateConfigurationRequest.cs` |
| `V1ConfigurationsRequest` | `src/AmazonMsk/Models/V1ConfigurationsRequest.cs` |
| `CreateConfigurationResponse` | `src/AmazonMsk/Models/CreateConfigurationResponse.cs` |
| `CreateConfigurationError` | `src/AmazonMsk/Errors/CreateConfigurationError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `ConflictException` | `src/AmazonMsk/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### DeleteConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConfiguration(DeleteConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `DeleteConfigurationResponse`
- **Result**: `Task<ApiResult<DeleteConfigurationResponse, DeleteConfigurationError>> DeleteConfigurationAsResult(DeleteConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConfigurationRequest` | `src/AmazonMsk/Requests/Configurations/DeleteConfigurationRequest.cs` |
| `DeleteConfigurationResponse` | `src/AmazonMsk/Models/DeleteConfigurationResponse.cs` |
| `DeleteConfigurationError` | `src/AmazonMsk/Errors/DeleteConfigurationError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### DescribeConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeConfiguration(DescribeConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `DescribeConfigurationResponse`
- **Result**: `Task<ApiResult<DescribeConfigurationResponse, DescribeConfigurationError>> DescribeConfigurationAsResult(DescribeConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeConfigurationRequest` | `src/AmazonMsk/Requests/Configurations/DescribeConfigurationRequest.cs` |
| `DescribeConfigurationResponse` | `src/AmazonMsk/Models/DescribeConfigurationResponse.cs` |
| `DescribeConfigurationError` | `src/AmazonMsk/Errors/DescribeConfigurationError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### DescribeConfigurationRevision

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeConfigurationRevision(DescribeConfigurationRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`, `Revision`
- **Returns**: `DescribeConfigurationRevisionResponse`
- **Result**: `Task<ApiResult<DescribeConfigurationRevisionResponse, DescribeConfigurationRevisionError>> DescribeConfigurationRevisionAsResult(DescribeConfigurationRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeConfigurationRevisionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeConfigurationRevisionRequest` | `src/AmazonMsk/Requests/Configurations/DescribeConfigurationRevisionRequest.cs` |
| `DescribeConfigurationRevisionResponse` | `src/AmazonMsk/Models/DescribeConfigurationRevisionResponse.cs` |
| `DescribeConfigurationRevisionError` | `src/AmazonMsk/Errors/DescribeConfigurationRevisionError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### ListConfigurationRevisions

- **Auth**: `options.Sigv4`
- **Signature**: `ListConfigurationRevisions(ListConfigurationRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListConfigurationRevisionsResponse`
- **Result**: `Task<ApiResult<ListConfigurationRevisionsResponse, ListConfigurationRevisionsError>> ListConfigurationRevisionsAsResult(ListConfigurationRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListConfigurationRevisionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConfigurationRevisionsRequest` | `src/AmazonMsk/Requests/Configurations/ListConfigurationRevisionsRequest.cs` |
| `ListConfigurationRevisionsResponse` | `src/AmazonMsk/Models/ListConfigurationRevisionsResponse.cs` |
| `ListConfigurationRevisionsError` | `src/AmazonMsk/Errors/ListConfigurationRevisionsError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### ListConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `ListConfigurations(ListConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListConfigurationsResponse`
- **Result**: `Task<ApiResult<ListConfigurationsResponse, ListConfigurationsError>> ListConfigurationsAsResult(ListConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConfigurationsRequest` | `src/AmazonMsk/Requests/Configurations/ListConfigurationsRequest.cs` |
| `ListConfigurationsResponse` | `src/AmazonMsk/Models/ListConfigurationsResponse.cs` |
| `ListConfigurationsError` | `src/AmazonMsk/Errors/ListConfigurationsError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### UpdateClusterConfiguration2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateClusterConfiguration2(UpdateClusterConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `UpdateClusterConfigurationResponse`
- **Result**: `Task<ApiResult<UpdateClusterConfigurationResponse, UpdateClusterConfiguration2Error>> UpdateClusterConfiguration2AsResult(UpdateClusterConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateClusterConfiguration2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateClusterConfiguration2Request` | `src/AmazonMsk/Requests/Configurations/UpdateClusterConfiguration2Request.cs` |
| `V1ClustersConfigurationRequest` | `src/AmazonMsk/Models/V1ClustersConfigurationRequest.cs` |
| `UpdateClusterConfigurationResponse` | `src/AmazonMsk/Models/UpdateClusterConfigurationResponse.cs` |
| `UpdateClusterConfiguration2Error` | `src/AmazonMsk/Errors/UpdateClusterConfiguration2Error.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### UpdateConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConfiguration(UpdateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `UpdateConfigurationResponse`
- **Result**: `Task<ApiResult<UpdateConfigurationResponse, UpdateConfigurationError>> UpdateConfigurationAsResult(UpdateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConfigurationRequest` | `src/AmazonMsk/Requests/Configurations/UpdateConfigurationRequest.cs` |
| `V1ConfigurationsRequestUpdateConfiguration` | `src/AmazonMsk/Models/V1ConfigurationsRequestUpdateConfiguration.cs` |
| `UpdateConfigurationResponse` | `src/AmazonMsk/Models/UpdateConfigurationResponse.cs` |
| `UpdateConfigurationError` | `src/AmazonMsk/Errors/UpdateConfigurationError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

