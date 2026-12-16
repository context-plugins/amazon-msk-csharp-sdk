<!-- Generated file — do not edit; regenerated with the SDK. -->

# Topics — operations

Accessor: `client.Topics` · Source: `src/AmazonMsk/Api/Topics.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTopic

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTopic(CreateTopicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `CreateTopicResponse`
- **Result**: `Task<ApiResult<CreateTopicResponse, CreateTopicError>> CreateTopicAsResult(CreateTopicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateTopicError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetUnknownTopicOrPartitionException([NotNullWhen(true)] out UnknownTopicOrPartitionException? value)` [404] · `TryGetClusterConnectivityException([NotNullWhen(true)] out ClusterConnectivityException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTopicRequest` | `src/AmazonMsk/Requests/Topics/CreateTopicRequest.cs` |
| `V1ClustersTopicsRequest` | `src/AmazonMsk/Models/V1ClustersTopicsRequest.cs` |
| `CreateTopicResponse` | `src/AmazonMsk/Models/CreateTopicResponse.cs` |
| `CreateTopicError` | `src/AmazonMsk/Errors/CreateTopicError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `UnknownTopicOrPartitionException` | `src/AmazonMsk/Models/UnknownTopicOrPartitionException.cs` |
| `ClusterConnectivityException` | `src/AmazonMsk/Models/ClusterConnectivityException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### DeleteTopic

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTopic(DeleteTopicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`, `TopicName`
- **Returns**: `DeleteTopicResponse`
- **Result**: `Task<ApiResult<DeleteTopicResponse, DeleteTopicError>> DeleteTopicAsResult(DeleteTopicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteTopicError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetClusterConnectivityException([NotNullWhen(true)] out ClusterConnectivityException? value)` [409] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTopicRequest` | `src/AmazonMsk/Requests/Topics/DeleteTopicRequest.cs` |
| `DeleteTopicResponse` | `src/AmazonMsk/Models/DeleteTopicResponse.cs` |
| `DeleteTopicError` | `src/AmazonMsk/Errors/DeleteTopicError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `ClusterConnectivityException` | `src/AmazonMsk/Models/ClusterConnectivityException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### DescribeTopic

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTopic(DescribeTopicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`, `TopicName`
- **Returns**: `DescribeTopicResponse`
- **Result**: `Task<ApiResult<DescribeTopicResponse, DescribeTopicError>> DescribeTopicAsResult(DescribeTopicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeTopicError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTopicRequest` | `src/AmazonMsk/Requests/Topics/DescribeTopicRequest.cs` |
| `DescribeTopicResponse` | `src/AmazonMsk/Models/DescribeTopicResponse.cs` |
| `DescribeTopicError` | `src/AmazonMsk/Errors/DescribeTopicError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### ListTopics

- **Auth**: `options.Sigv4`
- **Signature**: `ListTopics(ListTopicsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `topicNameFilter` ← `TopicNameFilter`
- **Returns**: `ListTopicsResponse`
- **Result**: `Task<ApiResult<ListTopicsResponse, ListTopicsError>> ListTopicsAsResult(ListTopicsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTopicsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTopicsRequest` | `src/AmazonMsk/Requests/Topics/ListTopicsRequest.cs` |
| `ListTopicsResponse` | `src/AmazonMsk/Models/ListTopicsResponse.cs` |
| `ListTopicsError` | `src/AmazonMsk/Errors/ListTopicsError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### UpdateTopic

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTopic(UpdateTopicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`, `TopicName`
- **Returns**: `UpdateTopicResponse`
- **Result**: `Task<ApiResult<UpdateTopicResponse, UpdateTopicError>> UpdateTopicAsResult(UpdateTopicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateTopicError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetClusterConnectivityException([NotNullWhen(true)] out ClusterConnectivityException? value)` [409] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTopicRequest` | `src/AmazonMsk/Requests/Topics/UpdateTopicRequest.cs` |
| `V1ClustersTopicsRequestUpdateTopic` | `src/AmazonMsk/Models/V1ClustersTopicsRequestUpdateTopic.cs` |
| `UpdateTopicResponse` | `src/AmazonMsk/Models/UpdateTopicResponse.cs` |
| `UpdateTopicError` | `src/AmazonMsk/Errors/UpdateTopicError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `ClusterConnectivityException` | `src/AmazonMsk/Models/ClusterConnectivityException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

