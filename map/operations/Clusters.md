<!-- Generated file — do not edit; regenerated with the SDK. -->

# Clusters — operations

Accessor: `client.Clusters` · Source: `src/AmazonMsk/Api/Clusters.cs` · 23 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchAssociateScramSecret

- **Auth**: `options.Sigv4`
- **Signature**: `BatchAssociateScramSecret(BatchAssociateScramSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `BatchAssociateScramSecretResponse`
- **Result**: `Task<ApiResult<BatchAssociateScramSecretResponse, BatchAssociateScramSecretError>> BatchAssociateScramSecretAsResult(BatchAssociateScramSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchAssociateScramSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchAssociateScramSecretRequest` | `src/AmazonMsk/Requests/Clusters/BatchAssociateScramSecretRequest.cs` |
| `V1ClustersScramSecretsRequest` | `src/AmazonMsk/Models/V1ClustersScramSecretsRequest.cs` |
| `BatchAssociateScramSecretResponse` | `src/AmazonMsk/Models/BatchAssociateScramSecretResponse.cs` |
| `BatchAssociateScramSecretError` | `src/AmazonMsk/Errors/BatchAssociateScramSecretError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### BatchDisassociateScramSecret

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDisassociateScramSecret(BatchDisassociateScramSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `BatchDisassociateScramSecretResponse`
- **Result**: `Task<ApiResult<BatchDisassociateScramSecretResponse, BatchDisassociateScramSecretError>> BatchDisassociateScramSecretAsResult(BatchDisassociateScramSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDisassociateScramSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDisassociateScramSecretRequest` | `src/AmazonMsk/Requests/Clusters/BatchDisassociateScramSecretRequest.cs` |
| `V1ClustersScramSecretsRequest` | `src/AmazonMsk/Models/V1ClustersScramSecretsRequest.cs` |
| `BatchDisassociateScramSecretResponse` | `src/AmazonMsk/Models/BatchDisassociateScramSecretResponse.cs` |
| `BatchDisassociateScramSecretError` | `src/AmazonMsk/Errors/BatchDisassociateScramSecretError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### CreateCluster

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCluster(CreateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateClusterResponse`
- **Result**: `Task<ApiResult<CreateClusterResponse, CreateClusterError>> CreateClusterAsResult(CreateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateClusterRequest` | `src/AmazonMsk/Requests/Clusters/CreateClusterRequest.cs` |
| `V1ClustersRequest` | `src/AmazonMsk/Models/V1ClustersRequest.cs` |
| `CreateClusterResponse` | `src/AmazonMsk/Models/CreateClusterResponse.cs` |
| `CreateClusterError` | `src/AmazonMsk/Errors/CreateClusterError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `ConflictException` | `src/AmazonMsk/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### CreateClusterV2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateClusterV2(CreateClusterV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateClusterV2Response`
- **Result**: `Task<ApiResult<CreateClusterV2Response, CreateClusterV2Error>> CreateClusterV2AsResult(CreateClusterV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateClusterV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateClusterV2Request` | `src/AmazonMsk/Requests/Clusters/CreateClusterV2Request.cs` |
| `ApiV2ClustersRequest` | `src/AmazonMsk/Models/ApiV2ClustersRequest.cs` |
| `CreateClusterV2Response` | `src/AmazonMsk/Models/CreateClusterV2Response.cs` |
| `CreateClusterV2Error` | `src/AmazonMsk/Errors/CreateClusterV2Error.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `ConflictException` | `src/AmazonMsk/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### DeleteCluster

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCluster(DeleteClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Query params (wire ← C#)**: `currentVersion` ← `CurrentVersion`
- **Returns**: `DeleteClusterResponse`
- **Result**: `Task<ApiResult<DeleteClusterResponse, DeleteClusterError>> DeleteClusterAsResult(DeleteClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteClusterRequest` | `src/AmazonMsk/Requests/Clusters/DeleteClusterRequest.cs` |
| `DeleteClusterResponse` | `src/AmazonMsk/Models/DeleteClusterResponse.cs` |
| `DeleteClusterError` | `src/AmazonMsk/Errors/DeleteClusterError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### DescribeCluster

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCluster(DescribeClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `DescribeClusterResponse`
- **Result**: `Task<ApiResult<DescribeClusterResponse, DescribeClusterError>> DescribeClusterAsResult(DescribeClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeClusterRequest` | `src/AmazonMsk/Requests/Clusters/DescribeClusterRequest.cs` |
| `DescribeClusterResponse` | `src/AmazonMsk/Models/DescribeClusterResponse.cs` |
| `DescribeClusterError` | `src/AmazonMsk/Errors/DescribeClusterError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### DescribeClusterV2

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeClusterV2(DescribeClusterV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `DescribeClusterV2Response`
- **Result**: `Task<ApiResult<DescribeClusterV2Response, DescribeClusterV2Error>> DescribeClusterV2AsResult(DescribeClusterV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeClusterV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeClusterV2Request` | `src/AmazonMsk/Requests/Clusters/DescribeClusterV2Request.cs` |
| `DescribeClusterV2Response` | `src/AmazonMsk/Models/DescribeClusterV2Response.cs` |
| `DescribeClusterV2Error` | `src/AmazonMsk/Errors/DescribeClusterV2Error.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### GetBootstrapBrokers

- **Auth**: `options.Sigv4`
- **Signature**: `GetBootstrapBrokers(GetBootstrapBrokersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `GetBootstrapBrokersResponse`
- **Result**: `Task<ApiResult<GetBootstrapBrokersResponse, GetBootstrapBrokersError>> GetBootstrapBrokersAsResult(GetBootstrapBrokersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBootstrapBrokersError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBootstrapBrokersRequest` | `src/AmazonMsk/Requests/Clusters/GetBootstrapBrokersRequest.cs` |
| `GetBootstrapBrokersResponse` | `src/AmazonMsk/Models/GetBootstrapBrokersResponse.cs` |
| `GetBootstrapBrokersError` | `src/AmazonMsk/Errors/GetBootstrapBrokersError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `ConflictException` | `src/AmazonMsk/Models/ConflictException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### ListClusterOperations

- **Auth**: `options.Sigv4`
- **Signature**: `ListClusterOperations(ListClusterOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListClusterOperationsResponse`
- **Result**: `Task<ApiResult<ListClusterOperationsResponse, ListClusterOperationsError>> ListClusterOperationsAsResult(ListClusterOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListClusterOperationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListClusterOperationsRequest` | `src/AmazonMsk/Requests/Clusters/ListClusterOperationsRequest.cs` |
| `ListClusterOperationsResponse` | `src/AmazonMsk/Models/ListClusterOperationsResponse.cs` |
| `ListClusterOperationsError` | `src/AmazonMsk/Errors/ListClusterOperationsError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### ListClusters

- **Auth**: `options.Sigv4`
- **Signature**: `ListClusters(ListClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `clusterNameFilter` ← `ClusterNameFilter`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListClustersResponse`
- **Result**: `Task<ApiResult<ListClustersResponse, ListClustersError>> ListClustersAsResult(ListClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListClustersError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListClustersRequest` | `src/AmazonMsk/Requests/Clusters/ListClustersRequest.cs` |
| `ListClustersResponse` | `src/AmazonMsk/Models/ListClustersResponse.cs` |
| `ListClustersError` | `src/AmazonMsk/Errors/ListClustersError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### ListClustersV2

- **Auth**: `options.Sigv4`
- **Signature**: `ListClustersV2(ListClustersV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `clusterNameFilter` ← `ClusterNameFilter`, `clusterTypeFilter` ← `ClusterTypeFilter`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListClustersV2Response`
- **Result**: `Task<ApiResult<ListClustersV2Response, ListClustersV2Error>> ListClustersV2AsResult(ListClustersV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListClustersV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListClustersV2Request` | `src/AmazonMsk/Requests/Clusters/ListClustersV2Request.cs` |
| `ListClustersV2Response` | `src/AmazonMsk/Models/ListClustersV2Response.cs` |
| `ListClustersV2Error` | `src/AmazonMsk/Errors/ListClustersV2Error.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### ListNodes

- **Auth**: `options.Sigv4`
- **Signature**: `ListNodes(ListNodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListNodesResponse`
- **Result**: `Task<ApiResult<ListNodesResponse, ListNodesError>> ListNodesAsResult(ListNodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNodesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNodesRequest` | `src/AmazonMsk/Requests/Clusters/ListNodesRequest.cs` |
| `ListNodesResponse` | `src/AmazonMsk/Models/ListNodesResponse.cs` |
| `ListNodesError` | `src/AmazonMsk/Errors/ListNodesError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### ListScramSecrets

- **Auth**: `options.Sigv4`
- **Signature**: `ListScramSecrets(ListScramSecretsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListScramSecretsResponse`
- **Result**: `Task<ApiResult<ListScramSecretsResponse, ListScramSecretsError>> ListScramSecretsAsResult(ListScramSecretsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListScramSecretsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListScramSecretsRequest` | `src/AmazonMsk/Requests/Clusters/ListScramSecretsRequest.cs` |
| `ListScramSecretsResponse` | `src/AmazonMsk/Models/ListScramSecretsResponse.cs` |
| `ListScramSecretsError` | `src/AmazonMsk/Errors/ListScramSecretsError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### RebootBroker

- **Auth**: `options.Sigv4`
- **Signature**: `RebootBroker(RebootBrokerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `RebootBrokerResponse`
- **Result**: `Task<ApiResult<RebootBrokerResponse, RebootBrokerError>> RebootBrokerAsResult(RebootBrokerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RebootBrokerError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RebootBrokerRequest` | `src/AmazonMsk/Requests/Clusters/RebootBrokerRequest.cs` |
| `V1ClustersRebootBrokerRequest` | `src/AmazonMsk/Models/V1ClustersRebootBrokerRequest.cs` |
| `RebootBrokerResponse` | `src/AmazonMsk/Models/RebootBrokerResponse.cs` |
| `RebootBrokerError` | `src/AmazonMsk/Errors/RebootBrokerError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### UpdateBrokerCount

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateBrokerCount(UpdateBrokerCountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `UpdateBrokerCountResponse`
- **Result**: `Task<ApiResult<UpdateBrokerCountResponse, UpdateBrokerCountError>> UpdateBrokerCountAsResult(UpdateBrokerCountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateBrokerCountError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBrokerCountRequest` | `src/AmazonMsk/Requests/Clusters/UpdateBrokerCountRequest.cs` |
| `V1ClustersNodesCountRequest` | `src/AmazonMsk/Models/V1ClustersNodesCountRequest.cs` |
| `UpdateBrokerCountResponse` | `src/AmazonMsk/Models/UpdateBrokerCountResponse.cs` |
| `UpdateBrokerCountError` | `src/AmazonMsk/Errors/UpdateBrokerCountError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### UpdateBrokerStorage

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateBrokerStorage(UpdateBrokerStorageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `UpdateBrokerStorageResponse`
- **Result**: `Task<ApiResult<UpdateBrokerStorageResponse, UpdateBrokerStorageError>> UpdateBrokerStorageAsResult(UpdateBrokerStorageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateBrokerStorageError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBrokerStorageRequest` | `src/AmazonMsk/Requests/Clusters/UpdateBrokerStorageRequest.cs` |
| `V1ClustersNodesStorageRequest` | `src/AmazonMsk/Models/V1ClustersNodesStorageRequest.cs` |
| `UpdateBrokerStorageResponse` | `src/AmazonMsk/Models/UpdateBrokerStorageResponse.cs` |
| `UpdateBrokerStorageError` | `src/AmazonMsk/Errors/UpdateBrokerStorageError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### UpdateBrokerType

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateBrokerType(UpdateBrokerTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `UpdateBrokerTypeResponse`
- **Result**: `Task<ApiResult<UpdateBrokerTypeResponse, UpdateBrokerTypeError>> UpdateBrokerTypeAsResult(UpdateBrokerTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateBrokerTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBrokerTypeRequest` | `src/AmazonMsk/Requests/Clusters/UpdateBrokerTypeRequest.cs` |
| `V1ClustersNodesTypeRequest` | `src/AmazonMsk/Models/V1ClustersNodesTypeRequest.cs` |
| `UpdateBrokerTypeResponse` | `src/AmazonMsk/Models/UpdateBrokerTypeResponse.cs` |
| `UpdateBrokerTypeError` | `src/AmazonMsk/Errors/UpdateBrokerTypeError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### UpdateClusterConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateClusterConfiguration(UpdateClusterConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `UpdateClusterConfigurationResponse`
- **Result**: `Task<ApiResult<UpdateClusterConfigurationResponse, UpdateClusterConfigurationError>> UpdateClusterConfigurationAsResult(UpdateClusterConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateClusterConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateClusterConfigurationRequest` | `src/AmazonMsk/Requests/Clusters/UpdateClusterConfigurationRequest.cs` |
| `V1ClustersConfigurationRequest` | `src/AmazonMsk/Models/V1ClustersConfigurationRequest.cs` |
| `UpdateClusterConfigurationResponse` | `src/AmazonMsk/Models/UpdateClusterConfigurationResponse.cs` |
| `UpdateClusterConfigurationError` | `src/AmazonMsk/Errors/UpdateClusterConfigurationError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### UpdateClusterKafkaVersion

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateClusterKafkaVersion(UpdateClusterKafkaVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `UpdateClusterKafkaVersionResponse`
- **Result**: `Task<ApiResult<UpdateClusterKafkaVersionResponse, UpdateClusterKafkaVersionError>> UpdateClusterKafkaVersionAsResult(UpdateClusterKafkaVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateClusterKafkaVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateClusterKafkaVersionRequest` | `src/AmazonMsk/Requests/Clusters/UpdateClusterKafkaVersionRequest.cs` |
| `V1ClustersVersionRequest` | `src/AmazonMsk/Models/V1ClustersVersionRequest.cs` |
| `UpdateClusterKafkaVersionResponse` | `src/AmazonMsk/Models/UpdateClusterKafkaVersionResponse.cs` |
| `UpdateClusterKafkaVersionError` | `src/AmazonMsk/Errors/UpdateClusterKafkaVersionError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### UpdateConnectivity

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConnectivity(UpdateConnectivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `UpdateConnectivityResponse`
- **Result**: `Task<ApiResult<UpdateConnectivityResponse, UpdateConnectivityError>> UpdateConnectivityAsResult(UpdateConnectivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateConnectivityError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConnectivityRequest` | `src/AmazonMsk/Requests/Clusters/UpdateConnectivityRequest.cs` |
| `V1ClustersConnectivityRequest` | `src/AmazonMsk/Models/V1ClustersConnectivityRequest.cs` |
| `UpdateConnectivityResponse` | `src/AmazonMsk/Models/UpdateConnectivityResponse.cs` |
| `UpdateConnectivityError` | `src/AmazonMsk/Errors/UpdateConnectivityError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### UpdateMonitoring

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateMonitoring(UpdateMonitoringRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `UpdateMonitoringResponse`
- **Result**: `Task<ApiResult<UpdateMonitoringResponse, UpdateMonitoringError>> UpdateMonitoringAsResult(UpdateMonitoringRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateMonitoringError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMonitoringRequest` | `src/AmazonMsk/Requests/Clusters/UpdateMonitoringRequest.cs` |
| `V1ClustersMonitoringRequest` | `src/AmazonMsk/Models/V1ClustersMonitoringRequest.cs` |
| `UpdateMonitoringResponse` | `src/AmazonMsk/Models/UpdateMonitoringResponse.cs` |
| `UpdateMonitoringError` | `src/AmazonMsk/Errors/UpdateMonitoringError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### UpdateSecurity

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSecurity(UpdateSecurityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `UpdateSecurityResponse`
- **Result**: `Task<ApiResult<UpdateSecurityResponse, UpdateSecurityError>> UpdateSecurityAsResult(UpdateSecurityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSecurityError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSecurityRequest` | `src/AmazonMsk/Requests/Clusters/UpdateSecurityRequest.cs` |
| `V1ClustersSecurityRequest` | `src/AmazonMsk/Models/V1ClustersSecurityRequest.cs` |
| `UpdateSecurityResponse` | `src/AmazonMsk/Models/UpdateSecurityResponse.cs` |
| `UpdateSecurityError` | `src/AmazonMsk/Errors/UpdateSecurityError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

### UpdateStorage

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateStorage(UpdateStorageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `UpdateStorageResponse`
- **Result**: `Task<ApiResult<UpdateStorageResponse, UpdateStorageError>> UpdateStorageAsResult(UpdateStorageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateStorageError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateStorageRequest` | `src/AmazonMsk/Requests/Clusters/UpdateStorageRequest.cs` |
| `V1ClustersStorageRequest` | `src/AmazonMsk/Models/V1ClustersStorageRequest.cs` |
| `UpdateStorageResponse` | `src/AmazonMsk/Models/UpdateStorageResponse.cs` |
| `UpdateStorageError` | `src/AmazonMsk/Errors/UpdateStorageError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `UnauthorizedException` | `src/AmazonMsk/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMsk/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMsk/Models/ServiceUnavailableException.cs` |

