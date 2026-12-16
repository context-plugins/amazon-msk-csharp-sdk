<!-- Generated file — do not edit; regenerated with the SDK. -->

# Policy — operations

Accessor: `client.Policy` · Source: `src/AmazonMsk/Api/Policy.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteClusterPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteClusterPolicy(DeleteClusterPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteClusterPolicyError>> DeleteClusterPolicyAsResult(DeleteClusterPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteClusterPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteClusterPolicyRequest` | `src/AmazonMsk/Requests/Policy/DeleteClusterPolicyRequest.cs` |
| `DeleteClusterPolicyError` | `src/AmazonMsk/Errors/DeleteClusterPolicyError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### GetClusterPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetClusterPolicy(GetClusterPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `GetClusterPolicyResponse`
- **Result**: `Task<ApiResult<GetClusterPolicyResponse, GetClusterPolicyError>> GetClusterPolicyAsResult(GetClusterPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetClusterPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetClusterPolicyRequest` | `src/AmazonMsk/Requests/Policy/GetClusterPolicyRequest.cs` |
| `GetClusterPolicyResponse` | `src/AmazonMsk/Models/GetClusterPolicyResponse.cs` |
| `GetClusterPolicyError` | `src/AmazonMsk/Errors/GetClusterPolicyError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMsk/Models/NotFoundException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

### PutClusterPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutClusterPolicy(PutClusterPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `PutClusterPolicyResponse`
- **Result**: `Task<ApiResult<PutClusterPolicyResponse, PutClusterPolicyError>> PutClusterPolicyAsResult(PutClusterPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutClusterPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutClusterPolicyRequest` | `src/AmazonMsk/Requests/Policy/PutClusterPolicyRequest.cs` |
| `V1ClustersPolicyRequest` | `src/AmazonMsk/Models/V1ClustersPolicyRequest.cs` |
| `PutClusterPolicyResponse` | `src/AmazonMsk/Models/PutClusterPolicyResponse.cs` |
| `PutClusterPolicyError` | `src/AmazonMsk/Errors/PutClusterPolicyError.cs` |
| `BadRequestException` | `src/AmazonMsk/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMsk/Models/ForbiddenException.cs` |
| `InternalServerErrorException` | `src/AmazonMsk/Models/InternalServerErrorException.cs` |

