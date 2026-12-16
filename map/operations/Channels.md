<!-- Generated file — do not edit; regenerated with the SDK. -->

# Channels — operations

Accessor: `client.Channels` · Source: `src/AmazonMsk/Api/Channels.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateChannel

- **Auth**: `options.Sigv4`
- **Signature**: `CreateChannel(CreateChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `CreateChannelResponse`
- **Result**: `Task<ApiResult<CreateChannelResponse, CreateChannelError>> CreateChannelAsResult(CreateChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateChannelRequest` | `src/AmazonMsk/Requests/Channels/CreateChannelRequest.cs` |
| `V1ClustersChannelsRequest` | `src/AmazonMsk/Models/V1ClustersChannelsRequest.cs` |
| `CreateChannelResponse` | `src/AmazonMsk/Models/CreateChannelResponse.cs` |
| `CreateChannelError` | `src/AmazonMsk/Errors/CreateChannelError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMsk/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### DeleteChannel

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteChannel(DeleteChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChannelArn`, `ClusterArn`
- **Returns**: `DeleteChannelResponse`
- **Result**: `Task<ApiResult<DeleteChannelResponse, DeleteChannelError>> DeleteChannelAsResult(DeleteChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteChannelRequest` | `src/AmazonMsk/Requests/Channels/DeleteChannelRequest.cs` |
| `DeleteChannelResponse` | `src/AmazonMsk/Models/DeleteChannelResponse.cs` |
| `DeleteChannelError` | `src/AmazonMsk/Errors/DeleteChannelError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### DescribeChannel

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeChannel(DescribeChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChannelArn`, `ClusterArn`
- **Returns**: `DescribeChannelResponse`
- **Result**: `Task<ApiResult<DescribeChannelResponse, DescribeChannelError>> DescribeChannelAsResult(DescribeChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeChannelRequest` | `src/AmazonMsk/Requests/Channels/DescribeChannelRequest.cs` |
| `DescribeChannelResponse` | `src/AmazonMsk/Models/DescribeChannelResponse.cs` |
| `DescribeChannelError` | `src/AmazonMsk/Errors/DescribeChannelError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### ListChannels

- **Auth**: `options.Sigv4`
- **Signature**: `ListChannels(ListChannelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `topicNameFilter` ← `TopicNameFilter`
- **Returns**: `ListChannelsResponse`
- **Result**: `Task<ApiResult<ListChannelsResponse, ListChannelsError>> ListChannelsAsResult(ListChannelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListChannelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListChannelsRequest` | `src/AmazonMsk/Requests/Channels/ListChannelsRequest.cs` |
| `ListChannelsResponse` | `src/AmazonMsk/Models/ListChannelsResponse.cs` |
| `ListChannelsError` | `src/AmazonMsk/Errors/ListChannelsError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### UpdateChannel

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateChannel(UpdateChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChannelArn`, `ClusterArn`
- **Returns**: `UpdateChannelResponse`
- **Result**: `Task<ApiResult<UpdateChannelResponse, UpdateChannelError>> UpdateChannelAsResult(UpdateChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateChannelRequest` | `src/AmazonMsk/Requests/Channels/UpdateChannelRequest.cs` |
| `V1ClustersChannelsRequestUpdateChannel` | `src/AmazonMsk/Models/V1ClustersChannelsRequestUpdateChannel.cs` |
| `UpdateChannelResponse` | `src/AmazonMsk/Models/UpdateChannelResponse.cs` |
| `UpdateChannelError` | `src/AmazonMsk/Errors/UpdateChannelError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

