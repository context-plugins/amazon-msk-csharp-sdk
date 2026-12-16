# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonMskClient](src/AmazonMsk/AmazonMskClient.cs)

## Channels

> Source: [Channels](src/AmazonMsk/Api/Channels.cs)

<details>
<summary><code>Task&lt;CreateChannelResponse&gt; CreateChannel(CreateChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a Channel that streams records from an Amazon MSK Express cluster topic to Amazon S3 or Apache Iceberg.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Channels.CreateChannel(new CreateChannelRequest { ClusterArn = "some example string" });
    // TODO: Handle 'response' of type CreateChannelResponse
}
catch (ApiException<CreateChannelError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Channels.CreateChannelAsResult(new CreateChannelRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateChannelResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateChannelRequest](src/AmazonMsk/Requests/Channels/CreateChannelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateChannelResponse](src/AmazonMsk/Models/CreateChannelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[CreateChannelError](src/AmazonMsk/Errors/CreateChannelError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateChannelResponse, CreateChannelError&gt;&gt; CreateChannelAsResult(CreateChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteChannelResponse&gt; DeleteChannel(DeleteChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the channel specified by channelArn from the cluster specified by clusterArn. The channel transitions through DELETING and is removed when the asynchronous delete completes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Channels.DeleteChannel(new DeleteChannelRequest
    {
        ChannelArn = "some example string",
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type DeleteChannelResponse
}
catch (ApiException<DeleteChannelError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Channels.DeleteChannelAsResult(new DeleteChannelRequest
{
    ChannelArn = "some example string",
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteChannelResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteChannelRequest](src/AmazonMsk/Requests/Channels/DeleteChannelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteChannelResponse](src/AmazonMsk/Models/DeleteChannelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DeleteChannelError](src/AmazonMsk/Errors/DeleteChannelError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteChannelResponse, DeleteChannelError&gt;&gt; DeleteChannelAsResult(DeleteChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeChannelResponse&gt; DescribeChannel(DescribeChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the current configuration and state of a channel.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Channels.DescribeChannel(new DescribeChannelRequest
    {
        ChannelArn = "some example string",
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeChannelResponse
}
catch (ApiException<DescribeChannelError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Channels.DescribeChannelAsResult(new DescribeChannelRequest
{
    ChannelArn = "some example string",
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeChannelResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeChannelRequest](src/AmazonMsk/Requests/Channels/DescribeChannelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeChannelResponse](src/AmazonMsk/Models/DescribeChannelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DescribeChannelError](src/AmazonMsk/Errors/DescribeChannelError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeChannelResponse, DescribeChannelError&gt;&gt; DescribeChannelAsResult(DescribeChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListChannelsResponse&gt; ListChannels(ListChannelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the list of channels in a cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Channels.ListChannels(new ListChannelsRequest { ClusterArn = "some example string" });
    // TODO: Handle 'response' of type ListChannelsResponse
}
catch (ApiException<ListChannelsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Channels.ListChannelsAsResult(new ListChannelsRequest { ClusterArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListChannelsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListChannelsRequest](src/AmazonMsk/Requests/Channels/ListChannelsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListChannelsResponse](src/AmazonMsk/Models/ListChannelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListChannelsError](src/AmazonMsk/Errors/ListChannelsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListChannelsResponse, ListChannelsError&gt;&gt; ListChannelsAsResult(ListChannelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateChannelResponse&gt; UpdateChannel(UpdateChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the destination configuration of an existing channel. Exactly one of icebergDestinationUpdate or s3DestinationUpdate must be supplied.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Channels.UpdateChannel(new UpdateChannelRequest
    {
        ChannelArn = "some example string",
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateChannelResponse
}
catch (ApiException<UpdateChannelError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Channels.UpdateChannelAsResult(new UpdateChannelRequest
{
    ChannelArn = "some example string",
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateChannelResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateChannelRequest](src/AmazonMsk/Requests/Channels/UpdateChannelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateChannelResponse](src/AmazonMsk/Models/UpdateChannelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[UpdateChannelError](src/AmazonMsk/Errors/UpdateChannelError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateChannelResponse, UpdateChannelError&gt;&gt; UpdateChannelAsResult(UpdateChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Clusters

> Source: [Clusters](src/AmazonMsk/Api/Clusters.cs)

<details>
<summary><code>Task&lt;BatchAssociateScramSecretResponse&gt; BatchAssociateScramSecret(BatchAssociateScramSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates one or more Scram Secrets with an Amazon MSK cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.BatchAssociateScramSecret(new BatchAssociateScramSecretRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type BatchAssociateScramSecretResponse
}
catch (ApiException<BatchAssociateScramSecretError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.BatchAssociateScramSecretAsResult(new BatchAssociateScramSecretRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchAssociateScramSecretResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchAssociateScramSecretRequest](src/AmazonMsk/Requests/Clusters/BatchAssociateScramSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchAssociateScramSecretResponse](src/AmazonMsk/Models/BatchAssociateScramSecretResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[BatchAssociateScramSecretError](src/AmazonMsk/Errors/BatchAssociateScramSecretError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchAssociateScramSecretResponse, BatchAssociateScramSecretError&gt;&gt; BatchAssociateScramSecretAsResult(BatchAssociateScramSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchDisassociateScramSecretResponse&gt; BatchDisassociateScramSecret(BatchDisassociateScramSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates one or more Scram Secrets from an Amazon MSK cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.BatchDisassociateScramSecret(new BatchDisassociateScramSecretRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type BatchDisassociateScramSecretResponse
}
catch (ApiException<BatchDisassociateScramSecretError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.BatchDisassociateScramSecretAsResult(new BatchDisassociateScramSecretRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchDisassociateScramSecretResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDisassociateScramSecretRequest](src/AmazonMsk/Requests/Clusters/BatchDisassociateScramSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchDisassociateScramSecretResponse](src/AmazonMsk/Models/BatchDisassociateScramSecretResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[BatchDisassociateScramSecretError](src/AmazonMsk/Errors/BatchDisassociateScramSecretError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchDisassociateScramSecretResponse, BatchDisassociateScramSecretError&gt;&gt; BatchDisassociateScramSecretAsResult(BatchDisassociateScramSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateClusterResponse&gt; CreateCluster(CreateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new MSK cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.CreateCluster(new CreateClusterRequest());
    // TODO: Handle 'response' of type CreateClusterResponse
}
catch (ApiException<CreateClusterError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.CreateClusterAsResult(new CreateClusterRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateClusterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateClusterRequest](src/AmazonMsk/Requests/Clusters/CreateClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateClusterResponse](src/AmazonMsk/Models/CreateClusterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[CreateClusterError](src/AmazonMsk/Errors/CreateClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateClusterResponse, CreateClusterError&gt;&gt; CreateClusterAsResult(CreateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateClusterV2Response&gt; CreateClusterV2(CreateClusterV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new MSK cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.CreateClusterV2(new CreateClusterV2Request());
    // TODO: Handle 'response' of type CreateClusterV2Response
}
catch (ApiException<CreateClusterV2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.CreateClusterV2AsResult(new CreateClusterV2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateClusterV2Response
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateClusterV2Request](src/AmazonMsk/Requests/Clusters/CreateClusterV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateClusterV2Response](src/AmazonMsk/Models/CreateClusterV2Response.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[CreateClusterV2Error](src/AmazonMsk/Errors/CreateClusterV2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateClusterV2Response, CreateClusterV2Error&gt;&gt; CreateClusterV2AsResult(CreateClusterV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteClusterResponse&gt; DeleteCluster(DeleteClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the MSK cluster specified by the Amazon Resource Name (ARN) in the request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.DeleteCluster(new DeleteClusterRequest { ClusterArn = "some example string" });
    // TODO: Handle 'response' of type DeleteClusterResponse
}
catch (ApiException<DeleteClusterError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.DeleteClusterAsResult(new DeleteClusterRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteClusterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteClusterRequest](src/AmazonMsk/Requests/Clusters/DeleteClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteClusterResponse](src/AmazonMsk/Models/DeleteClusterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DeleteClusterError](src/AmazonMsk/Errors/DeleteClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteClusterResponse, DeleteClusterError&gt;&gt; DeleteClusterAsResult(DeleteClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeClusterResponse&gt; DescribeCluster(DescribeClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a description of the MSK cluster whose Amazon Resource Name (ARN) is specified in the request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.DescribeCluster(new DescribeClusterRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeClusterResponse
}
catch (ApiException<DescribeClusterError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.DescribeClusterAsResult(new DescribeClusterRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeClusterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeClusterRequest](src/AmazonMsk/Requests/Clusters/DescribeClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeClusterResponse](src/AmazonMsk/Models/DescribeClusterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DescribeClusterError](src/AmazonMsk/Errors/DescribeClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeClusterResponse, DescribeClusterError&gt;&gt; DescribeClusterAsResult(DescribeClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeClusterV2Response&gt; DescribeClusterV2(DescribeClusterV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a description of the MSK cluster whose Amazon Resource Name (ARN) is specified in the request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.DescribeClusterV2(new DescribeClusterV2Request
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeClusterV2Response
}
catch (ApiException<DescribeClusterV2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.DescribeClusterV2AsResult(new DescribeClusterV2Request
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeClusterV2Response
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeClusterV2Request](src/AmazonMsk/Requests/Clusters/DescribeClusterV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeClusterV2Response](src/AmazonMsk/Models/DescribeClusterV2Response.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DescribeClusterV2Error](src/AmazonMsk/Errors/DescribeClusterV2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeClusterV2Response, DescribeClusterV2Error&gt;&gt; DescribeClusterV2AsResult(DescribeClusterV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetBootstrapBrokersResponse&gt; GetBootstrapBrokers(GetBootstrapBrokersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A list of brokers that a client application can use to bootstrap. This list doesn't necessarily include all of the brokers in the cluster. The following Python 3.6 example shows how you can use the Amazon Resource Name (ARN) of a cluster to get its bootstrap brokers. If you don't know the ARN of your cluster, you can use the ListClusters operation to get the ARNs of all the clusters in this account and Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.GetBootstrapBrokers(new GetBootstrapBrokersRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type GetBootstrapBrokersResponse
}
catch (ApiException<GetBootstrapBrokersError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.GetBootstrapBrokersAsResult(new GetBootstrapBrokersRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetBootstrapBrokersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBootstrapBrokersRequest](src/AmazonMsk/Requests/Clusters/GetBootstrapBrokersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBootstrapBrokersResponse](src/AmazonMsk/Models/GetBootstrapBrokersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[GetBootstrapBrokersError](src/AmazonMsk/Errors/GetBootstrapBrokersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetBootstrapBrokersResponse, GetBootstrapBrokersError&gt;&gt; GetBootstrapBrokersAsResult(GetBootstrapBrokersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListClusterOperationsResponse&gt; ListClusterOperations(ListClusterOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all the operations that have been performed on the specified MSK cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.ListClusterOperations(new ListClusterOperationsRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type ListClusterOperationsResponse
}
catch (ApiException<ListClusterOperationsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.ListClusterOperationsAsResult(new ListClusterOperationsRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListClusterOperationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListClusterOperationsRequest](src/AmazonMsk/Requests/Clusters/ListClusterOperationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListClusterOperationsResponse](src/AmazonMsk/Models/ListClusterOperationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListClusterOperationsError](src/AmazonMsk/Errors/ListClusterOperationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListClusterOperationsResponse, ListClusterOperationsError&gt;&gt; ListClusterOperationsAsResult(ListClusterOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListClustersResponse&gt; ListClusters(ListClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all the MSK clusters in the current Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.ListClusters(new ListClustersRequest());
    // TODO: Handle 'response' of type ListClustersResponse
}
catch (ApiException<ListClustersError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.ListClustersAsResult(new ListClustersRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListClustersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListClustersRequest](src/AmazonMsk/Requests/Clusters/ListClustersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListClustersResponse](src/AmazonMsk/Models/ListClustersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListClustersError](src/AmazonMsk/Errors/ListClustersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListClustersResponse, ListClustersError&gt;&gt; ListClustersAsResult(ListClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListClustersV2Response&gt; ListClustersV2(ListClustersV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all the MSK clusters in the current Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.ListClustersV2(new ListClustersV2Request());
    // TODO: Handle 'response' of type ListClustersV2Response
}
catch (ApiException<ListClustersV2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.ListClustersV2AsResult(new ListClustersV2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListClustersV2Response
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListClustersV2Request](src/AmazonMsk/Requests/Clusters/ListClustersV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListClustersV2Response](src/AmazonMsk/Models/ListClustersV2Response.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListClustersV2Error](src/AmazonMsk/Errors/ListClustersV2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListClustersV2Response, ListClustersV2Error&gt;&gt; ListClustersV2AsResult(ListClustersV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNodesResponse&gt; ListNodes(ListNodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the broker nodes in the cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.ListNodes(new ListNodesRequest { ClusterArn = "some example string" });
    // TODO: Handle 'response' of type ListNodesResponse
}
catch (ApiException<ListNodesError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.ListNodesAsResult(new ListNodesRequest { ClusterArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListNodesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNodesRequest](src/AmazonMsk/Requests/Clusters/ListNodesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNodesResponse](src/AmazonMsk/Models/ListNodesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListNodesError](src/AmazonMsk/Errors/ListNodesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListNodesResponse, ListNodesError&gt;&gt; ListNodesAsResult(ListNodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListScramSecretsResponse&gt; ListScramSecrets(ListScramSecretsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the Scram Secrets associated with an Amazon MSK cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.ListScramSecrets(new ListScramSecretsRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type ListScramSecretsResponse
}
catch (ApiException<ListScramSecretsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.ListScramSecretsAsResult(new ListScramSecretsRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListScramSecretsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListScramSecretsRequest](src/AmazonMsk/Requests/Clusters/ListScramSecretsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListScramSecretsResponse](src/AmazonMsk/Models/ListScramSecretsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListScramSecretsError](src/AmazonMsk/Errors/ListScramSecretsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListScramSecretsResponse, ListScramSecretsError&gt;&gt; ListScramSecretsAsResult(ListScramSecretsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RebootBrokerResponse&gt; RebootBroker(RebootBrokerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Reboots brokers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.RebootBroker(new RebootBrokerRequest { ClusterArn = "some example string" });
    // TODO: Handle 'response' of type RebootBrokerResponse
}
catch (ApiException<RebootBrokerError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.RebootBrokerAsResult(new RebootBrokerRequest { ClusterArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RebootBrokerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RebootBrokerRequest](src/AmazonMsk/Requests/Clusters/RebootBrokerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RebootBrokerResponse](src/AmazonMsk/Models/RebootBrokerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[RebootBrokerError](src/AmazonMsk/Errors/RebootBrokerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RebootBrokerResponse, RebootBrokerError&gt;&gt; RebootBrokerAsResult(RebootBrokerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateBrokerCountResponse&gt; UpdateBrokerCount(UpdateBrokerCountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the number of broker nodes in the cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.UpdateBrokerCount(new UpdateBrokerCountRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateBrokerCountResponse
}
catch (ApiException<UpdateBrokerCountError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.UpdateBrokerCountAsResult(new UpdateBrokerCountRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateBrokerCountResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateBrokerCountRequest](src/AmazonMsk/Requests/Clusters/UpdateBrokerCountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateBrokerCountResponse](src/AmazonMsk/Models/UpdateBrokerCountResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[UpdateBrokerCountError](src/AmazonMsk/Errors/UpdateBrokerCountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateBrokerCountResponse, UpdateBrokerCountError&gt;&gt; UpdateBrokerCountAsResult(UpdateBrokerCountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateBrokerStorageResponse&gt; UpdateBrokerStorage(UpdateBrokerStorageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the EBS storage associated with MSK brokers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.UpdateBrokerStorage(new UpdateBrokerStorageRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateBrokerStorageResponse
}
catch (ApiException<UpdateBrokerStorageError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.UpdateBrokerStorageAsResult(new UpdateBrokerStorageRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateBrokerStorageResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateBrokerStorageRequest](src/AmazonMsk/Requests/Clusters/UpdateBrokerStorageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateBrokerStorageResponse](src/AmazonMsk/Models/UpdateBrokerStorageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[UpdateBrokerStorageError](src/AmazonMsk/Errors/UpdateBrokerStorageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateBrokerStorageResponse, UpdateBrokerStorageError&gt;&gt; UpdateBrokerStorageAsResult(UpdateBrokerStorageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateBrokerTypeResponse&gt; UpdateBrokerType(UpdateBrokerTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates EC2 instance type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.UpdateBrokerType(new UpdateBrokerTypeRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateBrokerTypeResponse
}
catch (ApiException<UpdateBrokerTypeError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.UpdateBrokerTypeAsResult(new UpdateBrokerTypeRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateBrokerTypeResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateBrokerTypeRequest](src/AmazonMsk/Requests/Clusters/UpdateBrokerTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateBrokerTypeResponse](src/AmazonMsk/Models/UpdateBrokerTypeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[UpdateBrokerTypeError](src/AmazonMsk/Errors/UpdateBrokerTypeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateBrokerTypeResponse, UpdateBrokerTypeError&gt;&gt; UpdateBrokerTypeAsResult(UpdateBrokerTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateClusterConfigurationResponse&gt; UpdateClusterConfiguration(UpdateClusterConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the cluster with the configuration that is specified in the request body.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.UpdateClusterConfiguration(new UpdateClusterConfigurationRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateClusterConfigurationResponse
}
catch (ApiException<UpdateClusterConfigurationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.UpdateClusterConfigurationAsResult(new UpdateClusterConfigurationRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateClusterConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateClusterConfigurationRequest](src/AmazonMsk/Requests/Clusters/UpdateClusterConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateClusterConfigurationResponse](src/AmazonMsk/Models/UpdateClusterConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[UpdateClusterConfigurationError](src/AmazonMsk/Errors/UpdateClusterConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateClusterConfigurationResponse, UpdateClusterConfigurationError&gt;&gt; UpdateClusterConfigurationAsResult(UpdateClusterConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateClusterKafkaVersionResponse&gt; UpdateClusterKafkaVersion(UpdateClusterKafkaVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the Apache Kafka version for the cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.UpdateClusterKafkaVersion(new UpdateClusterKafkaVersionRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateClusterKafkaVersionResponse
}
catch (ApiException<UpdateClusterKafkaVersionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.UpdateClusterKafkaVersionAsResult(new UpdateClusterKafkaVersionRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateClusterKafkaVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateClusterKafkaVersionRequest](src/AmazonMsk/Requests/Clusters/UpdateClusterKafkaVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateClusterKafkaVersionResponse](src/AmazonMsk/Models/UpdateClusterKafkaVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[UpdateClusterKafkaVersionError](src/AmazonMsk/Errors/UpdateClusterKafkaVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateClusterKafkaVersionResponse, UpdateClusterKafkaVersionError&gt;&gt; UpdateClusterKafkaVersionAsResult(UpdateClusterKafkaVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateConnectivityResponse&gt; UpdateConnectivity(UpdateConnectivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the cluster's connectivity configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.UpdateConnectivity(new UpdateConnectivityRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateConnectivityResponse
}
catch (ApiException<UpdateConnectivityError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.UpdateConnectivityAsResult(new UpdateConnectivityRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateConnectivityResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConnectivityRequest](src/AmazonMsk/Requests/Clusters/UpdateConnectivityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateConnectivityResponse](src/AmazonMsk/Models/UpdateConnectivityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[UpdateConnectivityError](src/AmazonMsk/Errors/UpdateConnectivityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateConnectivityResponse, UpdateConnectivityError&gt;&gt; UpdateConnectivityAsResult(UpdateConnectivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateMonitoringResponse&gt; UpdateMonitoring(UpdateMonitoringRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the monitoring settings for the cluster. You can use this operation to specify which Apache Kafka metrics you want Amazon MSK to send to Amazon CloudWatch. You can also specify settings for open monitoring with Prometheus.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.UpdateMonitoring(new UpdateMonitoringRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateMonitoringResponse
}
catch (ApiException<UpdateMonitoringError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.UpdateMonitoringAsResult(new UpdateMonitoringRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateMonitoringResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMonitoringRequest](src/AmazonMsk/Requests/Clusters/UpdateMonitoringRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateMonitoringResponse](src/AmazonMsk/Models/UpdateMonitoringResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[UpdateMonitoringError](src/AmazonMsk/Errors/UpdateMonitoringError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateMonitoringResponse, UpdateMonitoringError&gt;&gt; UpdateMonitoringAsResult(UpdateMonitoringRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateSecurityResponse&gt; UpdateSecurity(UpdateSecurityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the security settings for the cluster. You can use this operation to specify encryption and authentication on existing clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.UpdateSecurity(new UpdateSecurityRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateSecurityResponse
}
catch (ApiException<UpdateSecurityError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.UpdateSecurityAsResult(new UpdateSecurityRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateSecurityResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSecurityRequest](src/AmazonMsk/Requests/Clusters/UpdateSecurityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateSecurityResponse](src/AmazonMsk/Models/UpdateSecurityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[UpdateSecurityError](src/AmazonMsk/Errors/UpdateSecurityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateSecurityResponse, UpdateSecurityError&gt;&gt; UpdateSecurityAsResult(UpdateSecurityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateStorageResponse&gt; UpdateStorage(UpdateStorageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates cluster broker volume size (or) sets cluster storage mode to TIERED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.UpdateStorage(new UpdateStorageRequest { ClusterArn = "some example string" });
    // TODO: Handle 'response' of type UpdateStorageResponse
}
catch (ApiException<UpdateStorageError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.UpdateStorageAsResult(new UpdateStorageRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateStorageResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateStorageRequest](src/AmazonMsk/Requests/Clusters/UpdateStorageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateStorageResponse](src/AmazonMsk/Models/UpdateStorageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[UpdateStorageError](src/AmazonMsk/Errors/UpdateStorageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateStorageResponse, UpdateStorageError&gt;&gt; UpdateStorageAsResult(UpdateStorageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CompatibleKafkaVersions

> Source: [CompatibleKafkaVersions](src/AmazonMsk/Api/CompatibleKafkaVersions.cs)

<details>
<summary><code>Task&lt;GetCompatibleKafkaVersionsResponse&gt; GetCompatibleKafkaVersions(GetCompatibleKafkaVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the Apache Kafka versions to which you can update the MSK cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CompatibleKafkaVersions.GetCompatibleKafkaVersions(
        new GetCompatibleKafkaVersionsRequest());
    // TODO: Handle 'response' of type GetCompatibleKafkaVersionsResponse
}
catch (ApiException<GetCompatibleKafkaVersionsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CompatibleKafkaVersions.GetCompatibleKafkaVersionsAsResult(
    new GetCompatibleKafkaVersionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetCompatibleKafkaVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCompatibleKafkaVersionsRequest](src/AmazonMsk/Requests/CompatibleKafkaVersions/GetCompatibleKafkaVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCompatibleKafkaVersionsResponse](src/AmazonMsk/Models/GetCompatibleKafkaVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[GetCompatibleKafkaVersionsError](src/AmazonMsk/Errors/GetCompatibleKafkaVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetCompatibleKafkaVersionsResponse, GetCompatibleKafkaVersionsError&gt;&gt; GetCompatibleKafkaVersionsAsResult(GetCompatibleKafkaVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Configurations

> Source: [Configurations](src/AmazonMsk/Api/Configurations.cs)

<details>
<summary><code>Task&lt;CreateConfigurationResponse&gt; CreateConfiguration(CreateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new MSK configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configurations.CreateConfiguration(new CreateConfigurationRequest());
    // TODO: Handle 'response' of type CreateConfigurationResponse
}
catch (ApiException<CreateConfigurationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Configurations.CreateConfigurationAsResult(new CreateConfigurationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConfigurationRequest](src/AmazonMsk/Requests/Configurations/CreateConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateConfigurationResponse](src/AmazonMsk/Models/CreateConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[CreateConfigurationError](src/AmazonMsk/Errors/CreateConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateConfigurationResponse, CreateConfigurationError&gt;&gt; CreateConfigurationAsResult(CreateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteConfigurationResponse&gt; DeleteConfiguration(DeleteConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an MSK Configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configurations.DeleteConfiguration(new DeleteConfigurationRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type DeleteConfigurationResponse
}
catch (ApiException<DeleteConfigurationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Configurations.DeleteConfigurationAsResult(new DeleteConfigurationRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConfigurationRequest](src/AmazonMsk/Requests/Configurations/DeleteConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteConfigurationResponse](src/AmazonMsk/Models/DeleteConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DeleteConfigurationError](src/AmazonMsk/Errors/DeleteConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteConfigurationResponse, DeleteConfigurationError&gt;&gt; DeleteConfigurationAsResult(DeleteConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeConfigurationResponse&gt; DescribeConfiguration(DescribeConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a description of this MSK configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configurations.DescribeConfiguration(new DescribeConfigurationRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeConfigurationResponse
}
catch (ApiException<DescribeConfigurationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Configurations.DescribeConfigurationAsResult(new DescribeConfigurationRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeConfigurationRequest](src/AmazonMsk/Requests/Configurations/DescribeConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeConfigurationResponse](src/AmazonMsk/Models/DescribeConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DescribeConfigurationError](src/AmazonMsk/Errors/DescribeConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeConfigurationResponse, DescribeConfigurationError&gt;&gt; DescribeConfigurationAsResult(DescribeConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeConfigurationRevisionResponse&gt; DescribeConfigurationRevision(DescribeConfigurationRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a description of this revision of the configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configurations.DescribeConfigurationRevision(new DescribeConfigurationRevisionRequest
    {
        Arn = "some example string",
        Revision = 1,
    });
    // TODO: Handle 'response' of type DescribeConfigurationRevisionResponse
}
catch (ApiException<DescribeConfigurationRevisionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Configurations.DescribeConfigurationRevisionAsResult(new DescribeConfigurationRevisionRequest
{
    Arn = "some example string",
    Revision = 1,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeConfigurationRevisionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeConfigurationRevisionRequest](src/AmazonMsk/Requests/Configurations/DescribeConfigurationRevisionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeConfigurationRevisionResponse](src/AmazonMsk/Models/DescribeConfigurationRevisionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DescribeConfigurationRevisionError](src/AmazonMsk/Errors/DescribeConfigurationRevisionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeConfigurationRevisionResponse, DescribeConfigurationRevisionError&gt;&gt; DescribeConfigurationRevisionAsResult(DescribeConfigurationRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConfigurationRevisionsResponse&gt; ListConfigurationRevisions(ListConfigurationRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all the MSK configurations in this Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configurations.ListConfigurationRevisions(new ListConfigurationRevisionsRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type ListConfigurationRevisionsResponse
}
catch (ApiException<ListConfigurationRevisionsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Configurations.ListConfigurationRevisionsAsResult(new ListConfigurationRevisionsRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListConfigurationRevisionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConfigurationRevisionsRequest](src/AmazonMsk/Requests/Configurations/ListConfigurationRevisionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConfigurationRevisionsResponse](src/AmazonMsk/Models/ListConfigurationRevisionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListConfigurationRevisionsError](src/AmazonMsk/Errors/ListConfigurationRevisionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListConfigurationRevisionsResponse, ListConfigurationRevisionsError&gt;&gt; ListConfigurationRevisionsAsResult(ListConfigurationRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConfigurationsResponse&gt; ListConfigurations(ListConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all the MSK configurations in this Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configurations.ListConfigurations(new ListConfigurationsRequest());
    // TODO: Handle 'response' of type ListConfigurationsResponse
}
catch (ApiException<ListConfigurationsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Configurations.ListConfigurationsAsResult(new ListConfigurationsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListConfigurationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConfigurationsRequest](src/AmazonMsk/Requests/Configurations/ListConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConfigurationsResponse](src/AmazonMsk/Models/ListConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListConfigurationsError](src/AmazonMsk/Errors/ListConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListConfigurationsResponse, ListConfigurationsError&gt;&gt; ListConfigurationsAsResult(ListConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateClusterConfigurationResponse&gt; UpdateClusterConfiguration2(UpdateClusterConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the cluster with the configuration that is specified in the request body.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configurations.UpdateClusterConfiguration2(new UpdateClusterConfiguration2Request
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateClusterConfigurationResponse
}
catch (ApiException<UpdateClusterConfiguration2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Configurations.UpdateClusterConfiguration2AsResult(new UpdateClusterConfiguration2Request
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateClusterConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateClusterConfiguration2Request](src/AmazonMsk/Requests/Configurations/UpdateClusterConfiguration2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateClusterConfigurationResponse](src/AmazonMsk/Models/UpdateClusterConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[UpdateClusterConfiguration2Error](src/AmazonMsk/Errors/UpdateClusterConfiguration2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateClusterConfigurationResponse, UpdateClusterConfiguration2Error&gt;&gt; UpdateClusterConfiguration2AsResult(UpdateClusterConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateConfigurationResponse&gt; UpdateConfiguration(UpdateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an MSK configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configurations.UpdateConfiguration(new UpdateConfigurationRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateConfigurationResponse
}
catch (ApiException<UpdateConfigurationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Configurations.UpdateConfigurationAsResult(new UpdateConfigurationRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConfigurationRequest](src/AmazonMsk/Requests/Configurations/UpdateConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateConfigurationResponse](src/AmazonMsk/Models/UpdateConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[UpdateConfigurationError](src/AmazonMsk/Errors/UpdateConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateConfigurationResponse, UpdateConfigurationError&gt;&gt; UpdateConfigurationAsResult(UpdateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Connectors

> Source: [Connectors](src/AmazonMsk/Api/Connectors.cs)

<details>
<summary><code>Task&lt;CreateConnectorResponse&gt; CreateConnector(CreateConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a connector using the specified properties.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.CreateConnector(new CreateConnectorRequest());
    // TODO: Handle 'response' of type CreateConnectorResponse
}
catch (ApiException<CreateConnectorError> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connectors.CreateConnectorAsResult(new CreateConnectorRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateConnectorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConnectorRequest](src/AmazonMsk/Requests/Connectors/CreateConnectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateConnectorResponse](src/AmazonMsk/Models/CreateConnectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[CreateConnectorError](src/AmazonMsk/Errors/CreateConnectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateConnectorResponse, CreateConnectorError&gt;&gt; CreateConnectorAsResult(CreateConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteConnectorResponse&gt; DeleteConnector(DeleteConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified connector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.DeleteConnector(new DeleteConnectorRequest
    {
        ConnectorArn = "some example string",
    });
    // TODO: Handle 'response' of type DeleteConnectorResponse
}
catch (ApiException<DeleteConnectorError> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connectors.DeleteConnectorAsResult(new DeleteConnectorRequest
{
    ConnectorArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteConnectorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConnectorRequest](src/AmazonMsk/Requests/Connectors/DeleteConnectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteConnectorResponse](src/AmazonMsk/Models/DeleteConnectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DeleteConnectorError](src/AmazonMsk/Errors/DeleteConnectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteConnectorResponse, DeleteConnectorError&gt;&gt; DeleteConnectorAsResult(DeleteConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeConnectorResponse&gt; DescribeConnector(DescribeConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns summary information about the connector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.DescribeConnector(new DescribeConnectorRequest
    {
        ConnectorArn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeConnectorResponse
}
catch (ApiException<DescribeConnectorError> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connectors.DescribeConnectorAsResult(new DescribeConnectorRequest
{
    ConnectorArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeConnectorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeConnectorRequest](src/AmazonMsk/Requests/Connectors/DescribeConnectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeConnectorResponse](src/AmazonMsk/Models/DescribeConnectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DescribeConnectorError](src/AmazonMsk/Errors/DescribeConnectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeConnectorResponse, DescribeConnectorError&gt;&gt; DescribeConnectorAsResult(DescribeConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConnectorsResponse&gt; ListConnectors(ListConnectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all the connectors in this account and Region. The list is limited to connectors whose name starts with the specified prefix. The response also includes a description of each of the listed connectors.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.ListConnectors(new ListConnectorsRequest());
    // TODO: Handle 'response' of type ListConnectorsResponse
}
catch (ApiException<ListConnectorsError> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connectors.ListConnectorsAsResult(new ListConnectorsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListConnectorsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConnectorsRequest](src/AmazonMsk/Requests/Connectors/ListConnectorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConnectorsResponse](src/AmazonMsk/Models/ListConnectorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListConnectorsError](src/AmazonMsk/Errors/ListConnectorsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListConnectorsResponse, ListConnectorsError&gt;&gt; ListConnectorsAsResult(ListConnectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateConnectorResponse&gt; UpdateConnector(UpdateConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified connector. In the request body, you can update either the connector's worker setting or its connector configuration, but not both in the same request. To update the worker setting, specify one or more of capacity, plugins, workerConfiguration, or useDefaultWorkerConfiguration. To update the connector configuration, specify only connectorConfiguration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.UpdateConnector(new UpdateConnectorRequest
    {
        ConnectorArn = "some example string",
        CurrentVersion = "some example string",
    });
    // TODO: Handle 'response' of type UpdateConnectorResponse
}
catch (ApiException<UpdateConnectorError> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connectors.UpdateConnectorAsResult(new UpdateConnectorRequest
{
    ConnectorArn = "some example string",
    CurrentVersion = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateConnectorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConnectorRequest](src/AmazonMsk/Requests/Connectors/UpdateConnectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateConnectorResponse](src/AmazonMsk/Models/UpdateConnectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[UpdateConnectorError](src/AmazonMsk/Errors/UpdateConnectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateConnectorResponse, UpdateConnectorError&gt;&gt; UpdateConnectorAsResult(UpdateConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CustomPlugins

> Source: [CustomPlugins](src/AmazonMsk/Api/CustomPlugins.cs)

<details>
<summary><code>Task&lt;CreateCustomPluginResponse&gt; CreateCustomPlugin(CreateCustomPluginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a custom plugin using the specified properties.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomPlugins.CreateCustomPlugin(new CreateCustomPluginRequest());
    // TODO: Handle 'response' of type CreateCustomPluginResponse
}
catch (ApiException<CreateCustomPluginError> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CustomPlugins.CreateCustomPluginAsResult(new CreateCustomPluginRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateCustomPluginResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCustomPluginRequest](src/AmazonMsk/Requests/CustomPlugins/CreateCustomPluginRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCustomPluginResponse](src/AmazonMsk/Models/CreateCustomPluginResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[CreateCustomPluginError](src/AmazonMsk/Errors/CreateCustomPluginError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateCustomPluginResponse, CreateCustomPluginError&gt;&gt; CreateCustomPluginAsResult(CreateCustomPluginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteCustomPluginResponse&gt; DeleteCustomPlugin(DeleteCustomPluginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a custom plugin.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomPlugins.DeleteCustomPlugin(new DeleteCustomPluginRequest
    {
        CustomPluginArn = "some example string",
    });
    // TODO: Handle 'response' of type DeleteCustomPluginResponse
}
catch (ApiException<DeleteCustomPluginError> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CustomPlugins.DeleteCustomPluginAsResult(new DeleteCustomPluginRequest
{
    CustomPluginArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteCustomPluginResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCustomPluginRequest](src/AmazonMsk/Requests/CustomPlugins/DeleteCustomPluginRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteCustomPluginResponse](src/AmazonMsk/Models/DeleteCustomPluginResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DeleteCustomPluginError](src/AmazonMsk/Errors/DeleteCustomPluginError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteCustomPluginResponse, DeleteCustomPluginError&gt;&gt; DeleteCustomPluginAsResult(DeleteCustomPluginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeCustomPluginResponse&gt; DescribeCustomPlugin(DescribeCustomPluginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A summary description of the custom plugin.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomPlugins.DescribeCustomPlugin(new DescribeCustomPluginRequest
    {
        CustomPluginArn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeCustomPluginResponse
}
catch (ApiException<DescribeCustomPluginError> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CustomPlugins.DescribeCustomPluginAsResult(new DescribeCustomPluginRequest
{
    CustomPluginArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeCustomPluginResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCustomPluginRequest](src/AmazonMsk/Requests/CustomPlugins/DescribeCustomPluginRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeCustomPluginResponse](src/AmazonMsk/Models/DescribeCustomPluginResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DescribeCustomPluginError](src/AmazonMsk/Errors/DescribeCustomPluginError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeCustomPluginResponse, DescribeCustomPluginError&gt;&gt; DescribeCustomPluginAsResult(DescribeCustomPluginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCustomPluginsResponse&gt; ListCustomPlugins(ListCustomPluginsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all of the custom plugins in this account and Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomPlugins.ListCustomPlugins(new ListCustomPluginsRequest());
    // TODO: Handle 'response' of type ListCustomPluginsResponse
}
catch (ApiException<ListCustomPluginsError> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CustomPlugins.ListCustomPluginsAsResult(new ListCustomPluginsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListCustomPluginsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCustomPluginsRequest](src/AmazonMsk/Requests/CustomPlugins/ListCustomPluginsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCustomPluginsResponse](src/AmazonMsk/Models/ListCustomPluginsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListCustomPluginsError](src/AmazonMsk/Errors/ListCustomPluginsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListCustomPluginsResponse, ListCustomPluginsError&gt;&gt; ListCustomPluginsAsResult(ListCustomPluginsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## KafkaVersions

> Source: [KafkaVersions](src/AmazonMsk/Api/KafkaVersions.cs)

<details>
<summary><code>Task&lt;ListKafkaVersionsResponse&gt; ListKafkaVersions(ListKafkaVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of Apache Kafka versions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KafkaVersions.ListKafkaVersions(new ListKafkaVersionsRequest());
    // TODO: Handle 'response' of type ListKafkaVersionsResponse
}
catch (ApiException<ListKafkaVersionsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.KafkaVersions.ListKafkaVersionsAsResult(new ListKafkaVersionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListKafkaVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListKafkaVersionsRequest](src/AmazonMsk/Requests/KafkaVersions/ListKafkaVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListKafkaVersionsResponse](src/AmazonMsk/Models/ListKafkaVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListKafkaVersionsError](src/AmazonMsk/Errors/ListKafkaVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListKafkaVersionsResponse, ListKafkaVersionsError&gt;&gt; ListKafkaVersionsAsResult(ListKafkaVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonMsk/Api/Operations.cs)

<details>
<summary><code>Task&lt;DescribeClusterOperationResponse&gt; DescribeClusterOperation(DescribeClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a description of the cluster operation specified by the ARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeClusterOperation(new DescribeClusterOperationRequest
    {
        ClusterOperationArn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeClusterOperationResponse
}
catch (ApiException<DescribeClusterOperationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeClusterOperationAsResult(new DescribeClusterOperationRequest
{
    ClusterOperationArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeClusterOperationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeClusterOperationRequest](src/AmazonMsk/Requests/Operations/DescribeClusterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeClusterOperationResponse](src/AmazonMsk/Models/DescribeClusterOperationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DescribeClusterOperationError](src/AmazonMsk/Errors/DescribeClusterOperationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeClusterOperationResponse, DescribeClusterOperationError&gt;&gt; DescribeClusterOperationAsResult(DescribeClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeClusterOperationV2Response&gt; DescribeClusterOperationV2(DescribeClusterOperationV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a description of the cluster operation specified by the ARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeClusterOperationV2(new DescribeClusterOperationV2Request
    {
        ClusterOperationArn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeClusterOperationV2Response
}
catch (ApiException<DescribeClusterOperationV2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeClusterOperationV2AsResult(new DescribeClusterOperationV2Request
{
    ClusterOperationArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeClusterOperationV2Response
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeClusterOperationV2Request](src/AmazonMsk/Requests/Operations/DescribeClusterOperationV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeClusterOperationV2Response](src/AmazonMsk/Models/DescribeClusterOperationV2Response.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DescribeClusterOperationV2Error](src/AmazonMsk/Errors/DescribeClusterOperationV2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeClusterOperationV2Response, DescribeClusterOperationV2Error&gt;&gt; DescribeClusterOperationV2AsResult(DescribeClusterOperationV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeConnectorOperationResponse&gt; DescribeConnectorOperation(DescribeConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the specified connector's operations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeConnectorOperation(new DescribeConnectorOperationRequest
    {
        ConnectorOperationArn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeConnectorOperationResponse
}
catch (ApiException<DescribeConnectorOperationError> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeConnectorOperationAsResult(new DescribeConnectorOperationRequest
{
    ConnectorOperationArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeConnectorOperationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeConnectorOperationRequest](src/AmazonMsk/Requests/Operations/DescribeConnectorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeConnectorOperationResponse](src/AmazonMsk/Models/DescribeConnectorOperationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DescribeConnectorOperationError](src/AmazonMsk/Errors/DescribeConnectorOperationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeConnectorOperationResponse, DescribeConnectorOperationError&gt;&gt; DescribeConnectorOperationAsResult(DescribeConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeTopicPartitionsResponse&gt; DescribeTopicPartitions(DescribeTopicPartitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns partition details of this topic on a MSK cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeTopicPartitions(new DescribeTopicPartitionsRequest
    {
        ClusterArn = "some example string",
        TopicName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeTopicPartitionsResponse
}
catch (ApiException<DescribeTopicPartitionsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeTopicPartitionsAsResult(new DescribeTopicPartitionsRequest
{
    ClusterArn = "some example string",
    TopicName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeTopicPartitionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTopicPartitionsRequest](src/AmazonMsk/Requests/Operations/DescribeTopicPartitionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeTopicPartitionsResponse](src/AmazonMsk/Models/DescribeTopicPartitionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DescribeTopicPartitionsError](src/AmazonMsk/Errors/DescribeTopicPartitionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeTopicPartitionsResponse, DescribeTopicPartitionsError&gt;&gt; DescribeTopicPartitionsAsResult(DescribeTopicPartitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListClientVpcConnectionsResponse&gt; ListClientVpcConnections(ListClientVpcConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all the VPC connections in this Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListClientVpcConnections(new ListClientVpcConnectionsRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type ListClientVpcConnectionsResponse
}
catch (ApiException<ListClientVpcConnectionsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListClientVpcConnectionsAsResult(new ListClientVpcConnectionsRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListClientVpcConnectionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListClientVpcConnectionsRequest](src/AmazonMsk/Requests/Operations/ListClientVpcConnectionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListClientVpcConnectionsResponse](src/AmazonMsk/Models/ListClientVpcConnectionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListClientVpcConnectionsError](src/AmazonMsk/Errors/ListClientVpcConnectionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListClientVpcConnectionsResponse, ListClientVpcConnectionsError&gt;&gt; ListClientVpcConnectionsAsResult(ListClientVpcConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListClusterOperationsResponse&gt; ListClusterOperations2(ListClusterOperations2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all the operations that have been performed on the specified MSK cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListClusterOperations2(new ListClusterOperations2Request
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type ListClusterOperationsResponse
}
catch (ApiException<ListClusterOperations2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListClusterOperations2AsResult(new ListClusterOperations2Request
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListClusterOperationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListClusterOperations2Request](src/AmazonMsk/Requests/Operations/ListClusterOperations2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListClusterOperationsResponse](src/AmazonMsk/Models/ListClusterOperationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListClusterOperations2Error](src/AmazonMsk/Errors/ListClusterOperations2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListClusterOperationsResponse, ListClusterOperations2Error&gt;&gt; ListClusterOperations2AsResult(ListClusterOperations2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListClusterOperationsV2Response&gt; ListClusterOperationsV2(ListClusterOperationsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all the operations that have been performed on the specified MSK cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListClusterOperationsV2(new ListClusterOperationsV2Request
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type ListClusterOperationsV2Response
}
catch (ApiException<ListClusterOperationsV2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListClusterOperationsV2AsResult(new ListClusterOperationsV2Request
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListClusterOperationsV2Response
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListClusterOperationsV2Request](src/AmazonMsk/Requests/Operations/ListClusterOperationsV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListClusterOperationsV2Response](src/AmazonMsk/Models/ListClusterOperationsV2Response.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListClusterOperationsV2Error](src/AmazonMsk/Errors/ListClusterOperationsV2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListClusterOperationsV2Response, ListClusterOperationsV2Error&gt;&gt; ListClusterOperationsV2AsResult(ListClusterOperationsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConnectorOperationsResponse&gt; ListConnectorOperations(ListConnectorOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists information about a connector's operation(s).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListConnectorOperations(new ListConnectorOperationsRequest
    {
        ConnectorArn = "some example string",
    });
    // TODO: Handle 'response' of type ListConnectorOperationsResponse
}
catch (ApiException<ListConnectorOperationsError> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListConnectorOperationsAsResult(new ListConnectorOperationsRequest
{
    ConnectorArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListConnectorOperationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConnectorOperationsRequest](src/AmazonMsk/Requests/Operations/ListConnectorOperationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConnectorOperationsResponse](src/AmazonMsk/Models/ListConnectorOperationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListConnectorOperationsError](src/AmazonMsk/Errors/ListConnectorOperationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListConnectorOperationsResponse, ListConnectorOperationsError&gt;&gt; ListConnectorOperationsAsResult(ListConnectorOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListVpcConnectionsResponse&gt; ListVpcConnections(ListVpcConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all the VPC connections in this Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListVpcConnections(new ListVpcConnectionsRequest());
    // TODO: Handle 'response' of type ListVpcConnectionsResponse
}
catch (ApiException<ListVpcConnectionsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListVpcConnectionsAsResult(new ListVpcConnectionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListVpcConnectionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVpcConnectionsRequest](src/AmazonMsk/Requests/Operations/ListVpcConnectionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListVpcConnectionsResponse](src/AmazonMsk/Models/ListVpcConnectionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListVpcConnectionsError](src/AmazonMsk/Errors/ListVpcConnectionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListVpcConnectionsResponse, ListVpcConnectionsError&gt;&gt; ListVpcConnectionsAsResult(ListVpcConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PauseConnectorResponse&gt; PauseConnector(PauseConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Pauses the specified connector. The operation runs asynchronously. To track the pause, pass the connector operation ARN from the response to DescribeConnectorOperation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PauseConnector(new PauseConnectorRequest
    {
        ConnectorArn = "some example string",
    });
    // TODO: Handle 'response' of type PauseConnectorResponse
}
catch (ApiException<PauseConnectorError> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PauseConnectorAsResult(new PauseConnectorRequest
{
    ConnectorArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PauseConnectorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PauseConnectorRequest](src/AmazonMsk/Requests/Operations/PauseConnectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PauseConnectorResponse](src/AmazonMsk/Models/PauseConnectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[PauseConnectorError](src/AmazonMsk/Errors/PauseConnectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PauseConnectorResponse, PauseConnectorError&gt;&gt; PauseConnectorAsResult(PauseConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RejectClientVpcConnection(RejectClientVpcConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns empty response.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RejectClientVpcConnection(new RejectClientVpcConnectionRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RejectClientVpcConnectionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RejectClientVpcConnectionAsResult(new RejectClientVpcConnectionRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RejectClientVpcConnectionRequest](src/AmazonMsk/Requests/Operations/RejectClientVpcConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[RejectClientVpcConnectionError](src/AmazonMsk/Errors/RejectClientVpcConnectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, RejectClientVpcConnectionError&gt;&gt; RejectClientVpcConnectionAsResult(RejectClientVpcConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RestartConnectorResponse&gt; RestartConnector(RestartConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Restarts the specified connector. By default, this operation restarts the connector and all of its tasks. This operation is asynchronous and returns a connector operation ARN that you can pass to DescribeConnectorOperation to track the state of the restart.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RestartConnector(new RestartConnectorRequest
    {
        ConnectorArn = "some example string",
    });
    // TODO: Handle 'response' of type RestartConnectorResponse
}
catch (ApiException<RestartConnectorError> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RestartConnectorAsResult(new RestartConnectorRequest
{
    ConnectorArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RestartConnectorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RestartConnectorRequest](src/AmazonMsk/Requests/Operations/RestartConnectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RestartConnectorResponse](src/AmazonMsk/Models/RestartConnectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[RestartConnectorError](src/AmazonMsk/Errors/RestartConnectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RestartConnectorResponse, RestartConnectorError&gt;&gt; RestartConnectorAsResult(RestartConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ResumeConnectorResponse&gt; ResumeConnector(ResumeConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Resumes the specified paused connector. The operation runs asynchronously. To track the resume, pass the connector operation ARN from the response to DescribeConnectorOperation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ResumeConnector(new ResumeConnectorRequest
    {
        ConnectorArn = "some example string",
    });
    // TODO: Handle 'response' of type ResumeConnectorResponse
}
catch (ApiException<ResumeConnectorError> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ResumeConnectorAsResult(new ResumeConnectorRequest
{
    ConnectorArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ResumeConnectorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResumeConnectorRequest](src/AmazonMsk/Requests/Operations/ResumeConnectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResumeConnectorResponse](src/AmazonMsk/Models/ResumeConnectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ResumeConnectorError](src/AmazonMsk/Errors/ResumeConnectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ResumeConnectorResponse, ResumeConnectorError&gt;&gt; ResumeConnectorAsResult(ResumeConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateRebalancingResponse&gt; UpdateRebalancing(UpdateRebalancingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this resource to update the intelligent rebalancing status of an Amazon MSK Provisioned cluster with Express brokers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateRebalancing(new UpdateRebalancingRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateRebalancingResponse
}
catch (ApiException<UpdateRebalancingError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateRebalancingAsResult(new UpdateRebalancingRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateRebalancingResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRebalancingRequest](src/AmazonMsk/Requests/Operations/UpdateRebalancingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateRebalancingResponse](src/AmazonMsk/Models/UpdateRebalancingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[UpdateRebalancingError](src/AmazonMsk/Errors/UpdateRebalancingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateRebalancingResponse, UpdateRebalancingError&gt;&gt; UpdateRebalancingAsResult(UpdateRebalancingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateReplicationInfoResponse&gt; UpdateReplicationInfo(UpdateReplicationInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates replication info of a replicator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateReplicationInfo(new UpdateReplicationInfoRequest
    {
        ReplicatorArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateReplicationInfoResponse
}
catch (ApiException<UpdateReplicationInfoError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateReplicationInfoAsResult(new UpdateReplicationInfoRequest
{
    ReplicatorArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateReplicationInfoResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateReplicationInfoRequest](src/AmazonMsk/Requests/Operations/UpdateReplicationInfoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateReplicationInfoResponse](src/AmazonMsk/Models/UpdateReplicationInfoResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[UpdateReplicationInfoError](src/AmazonMsk/Errors/UpdateReplicationInfoError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateReplicationInfoResponse, UpdateReplicationInfoError&gt;&gt; UpdateReplicationInfoAsResult(UpdateReplicationInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Policy

> Source: [Policy](src/AmazonMsk/Api/Policy.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteClusterPolicy(DeleteClusterPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the MSK cluster policy specified by the Amazon Resource Name (ARN) in the request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.DeleteClusterPolicy(new DeleteClusterPolicyRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteClusterPolicyError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policy.DeleteClusterPolicyAsResult(new DeleteClusterPolicyRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteClusterPolicyRequest](src/AmazonMsk/Requests/Policy/DeleteClusterPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DeleteClusterPolicyError](src/AmazonMsk/Errors/DeleteClusterPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteClusterPolicyError&gt;&gt; DeleteClusterPolicyAsResult(DeleteClusterPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClusterPolicyResponse&gt; GetClusterPolicy(GetClusterPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the MSK cluster policy specified by the Amazon Resource Name (ARN) in the request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.GetClusterPolicy(new GetClusterPolicyRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type GetClusterPolicyResponse
}
catch (ApiException<GetClusterPolicyError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policy.GetClusterPolicyAsResult(new GetClusterPolicyRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetClusterPolicyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClusterPolicyRequest](src/AmazonMsk/Requests/Policy/GetClusterPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClusterPolicyResponse](src/AmazonMsk/Models/GetClusterPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[GetClusterPolicyError](src/AmazonMsk/Errors/GetClusterPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetClusterPolicyResponse, GetClusterPolicyError&gt;&gt; GetClusterPolicyAsResult(GetClusterPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutClusterPolicyResponse&gt; PutClusterPolicy(PutClusterPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates the MSK cluster policy specified by the cluster Amazon Resource Name (ARN) in the request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.PutClusterPolicy(new PutClusterPolicyRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type PutClusterPolicyResponse
}
catch (ApiException<PutClusterPolicyError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policy.PutClusterPolicyAsResult(new PutClusterPolicyRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PutClusterPolicyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutClusterPolicyRequest](src/AmazonMsk/Requests/Policy/PutClusterPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutClusterPolicyResponse](src/AmazonMsk/Models/PutClusterPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[PutClusterPolicyError](src/AmazonMsk/Errors/PutClusterPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PutClusterPolicyResponse, PutClusterPolicyError&gt;&gt; PutClusterPolicyAsResult(PutClusterPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Replication

> Source: [Replication](src/AmazonMsk/Api/Replication.cs)

<details>
<summary><code>Task&lt;CreateReplicatorResponse&gt; CreateReplicator(CreateReplicatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates the replicator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Replication.CreateReplicator(new CreateReplicatorRequest());
    // TODO: Handle 'response' of type CreateReplicatorResponse
}
catch (ApiException<CreateReplicatorError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Replication.CreateReplicatorAsResult(new CreateReplicatorRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateReplicatorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateReplicatorRequest](src/AmazonMsk/Requests/Replication/CreateReplicatorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateReplicatorResponse](src/AmazonMsk/Models/CreateReplicatorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[CreateReplicatorError](src/AmazonMsk/Errors/CreateReplicatorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateReplicatorResponse, CreateReplicatorError&gt;&gt; CreateReplicatorAsResult(CreateReplicatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteReplicatorResponse&gt; DeleteReplicator(DeleteReplicatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a replicator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Replication.DeleteReplicator(new DeleteReplicatorRequest
    {
        ReplicatorArn = "some example string",
    });
    // TODO: Handle 'response' of type DeleteReplicatorResponse
}
catch (ApiException<DeleteReplicatorError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Replication.DeleteReplicatorAsResult(new DeleteReplicatorRequest
{
    ReplicatorArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteReplicatorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteReplicatorRequest](src/AmazonMsk/Requests/Replication/DeleteReplicatorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteReplicatorResponse](src/AmazonMsk/Models/DeleteReplicatorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DeleteReplicatorError](src/AmazonMsk/Errors/DeleteReplicatorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteReplicatorResponse, DeleteReplicatorError&gt;&gt; DeleteReplicatorAsResult(DeleteReplicatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeReplicatorResponse&gt; DescribeReplicator(DescribeReplicatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a replicator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Replication.DescribeReplicator(new DescribeReplicatorRequest
    {
        ReplicatorArn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeReplicatorResponse
}
catch (ApiException<DescribeReplicatorError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Replication.DescribeReplicatorAsResult(new DescribeReplicatorRequest
{
    ReplicatorArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeReplicatorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReplicatorRequest](src/AmazonMsk/Requests/Replication/DescribeReplicatorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeReplicatorResponse](src/AmazonMsk/Models/DescribeReplicatorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DescribeReplicatorError](src/AmazonMsk/Errors/DescribeReplicatorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeReplicatorResponse, DescribeReplicatorError&gt;&gt; DescribeReplicatorAsResult(DescribeReplicatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListReplicatorsResponse&gt; ListReplicators(ListReplicatorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the replicators.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Replication.ListReplicators(new ListReplicatorsRequest());
    // TODO: Handle 'response' of type ListReplicatorsResponse
}
catch (ApiException<ListReplicatorsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Replication.ListReplicatorsAsResult(new ListReplicatorsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListReplicatorsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListReplicatorsRequest](src/AmazonMsk/Requests/Replication/ListReplicatorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListReplicatorsResponse](src/AmazonMsk/Models/ListReplicatorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListReplicatorsError](src/AmazonMsk/Errors/ListReplicatorsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListReplicatorsResponse, ListReplicatorsError&gt;&gt; ListReplicatorsAsResult(ListReplicatorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonMsk/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the tags associated with the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonMsk/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonMsk/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonMsk/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;KafkaconnectListTagsForResourceResponse&gt; ListTagsForResource1(ListTagsForResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the tags attached to the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource1(new ListTagsForResource1Request
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type KafkaconnectListTagsForResourceResponse
}
catch (ApiException<ListTagsForResource1Error> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResource1AsResult(new ListTagsForResource1Request
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type KafkaconnectListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResource1Request](src/AmazonMsk/Requests/Tags/ListTagsForResource1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[KafkaconnectListTagsForResourceResponse](src/AmazonMsk/Models/KafkaconnectListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResource1Error](src/AmazonMsk/Errors/ListTagsForResource1Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;KafkaconnectListTagsForResourceResponse, ListTagsForResource1Error&gt;&gt; ListTagsForResource1AsResult(ListTagsForResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds tags to the specified MSK resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonMsk/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonMsk/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource1(TagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches tags to the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource1(new TagResource1Request { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResource1Error> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResource1AsResult(new TagResource1Request { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResource1Request](src/AmazonMsk/Requests/Tags/TagResource1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[TagResource1Error](src/AmazonMsk/Errors/TagResource1Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResource1Error&gt;&gt; TagResource1AsResult(TagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the tags associated with the keys that are provided in the query.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonMsk/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonMsk/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource1(UntagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource1(new UntagResource1Request
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResource1Error> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResource1AsResult(new UntagResource1Request
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResource1Request](src/AmazonMsk/Requests/Tags/UntagResource1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[UntagResource1Error](src/AmazonMsk/Errors/UntagResource1Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResource1Error&gt;&gt; UntagResource1AsResult(UntagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Topics

> Source: [Topics](src/AmazonMsk/Api/Topics.cs)

<details>
<summary><code>Task&lt;CreateTopicResponse&gt; CreateTopic(CreateTopicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a topic in the specified MSK cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Topics.CreateTopic(new CreateTopicRequest { ClusterArn = "some example string" });
    // TODO: Handle 'response' of type CreateTopicResponse
}
catch (ApiException<CreateTopicError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Topics.CreateTopicAsResult(new CreateTopicRequest { ClusterArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateTopicResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTopicRequest](src/AmazonMsk/Requests/Topics/CreateTopicRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateTopicResponse](src/AmazonMsk/Models/CreateTopicResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[CreateTopicError](src/AmazonMsk/Errors/CreateTopicError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateTopicResponse, CreateTopicError&gt;&gt; CreateTopicAsResult(CreateTopicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteTopicResponse&gt; DeleteTopic(DeleteTopicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a topic in the specified MSK cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Topics.DeleteTopic(new DeleteTopicRequest
    {
        ClusterArn = "some example string",
        TopicName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteTopicResponse
}
catch (ApiException<DeleteTopicError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Topics.DeleteTopicAsResult(new DeleteTopicRequest
{
    ClusterArn = "some example string",
    TopicName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteTopicResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTopicRequest](src/AmazonMsk/Requests/Topics/DeleteTopicRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteTopicResponse](src/AmazonMsk/Models/DeleteTopicResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DeleteTopicError](src/AmazonMsk/Errors/DeleteTopicError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteTopicResponse, DeleteTopicError&gt;&gt; DeleteTopicAsResult(DeleteTopicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeTopicResponse&gt; DescribeTopic(DescribeTopicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns topic details of this topic on a MSK cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Topics.DescribeTopic(new DescribeTopicRequest
    {
        ClusterArn = "some example string",
        TopicName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeTopicResponse
}
catch (ApiException<DescribeTopicError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Topics.DescribeTopicAsResult(new DescribeTopicRequest
{
    ClusterArn = "some example string",
    TopicName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeTopicResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTopicRequest](src/AmazonMsk/Requests/Topics/DescribeTopicRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeTopicResponse](src/AmazonMsk/Models/DescribeTopicResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DescribeTopicError](src/AmazonMsk/Errors/DescribeTopicError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeTopicResponse, DescribeTopicError&gt;&gt; DescribeTopicAsResult(DescribeTopicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTopicsResponse&gt; ListTopics(ListTopicsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List topics in a MSK cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Topics.ListTopics(new ListTopicsRequest { ClusterArn = "some example string" });
    // TODO: Handle 'response' of type ListTopicsResponse
}
catch (ApiException<ListTopicsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Topics.ListTopicsAsResult(new ListTopicsRequest { ClusterArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTopicsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTopicsRequest](src/AmazonMsk/Requests/Topics/ListTopicsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTopicsResponse](src/AmazonMsk/Models/ListTopicsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListTopicsError](src/AmazonMsk/Errors/ListTopicsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTopicsResponse, ListTopicsError&gt;&gt; ListTopicsAsResult(ListTopicsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateTopicResponse&gt; UpdateTopic(UpdateTopicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of the specified topic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Topics.UpdateTopic(new UpdateTopicRequest
    {
        ClusterArn = "some example string",
        TopicName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateTopicResponse
}
catch (ApiException<UpdateTopicError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Topics.UpdateTopicAsResult(new UpdateTopicRequest
{
    ClusterArn = "some example string",
    TopicName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateTopicResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTopicRequest](src/AmazonMsk/Requests/Topics/UpdateTopicRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateTopicResponse](src/AmazonMsk/Models/UpdateTopicResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[UpdateTopicError](src/AmazonMsk/Errors/UpdateTopicError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateTopicResponse, UpdateTopicError&gt;&gt; UpdateTopicAsResult(UpdateTopicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## VpcConnectionApi

> Source: [VpcConnectionApi](src/AmazonMsk/Api/VpcConnectionApi.cs)

<details>
<summary><code>Task&lt;CreateVpcConnectionResponse&gt; CreateVpcConnection(CreateVpcConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new MSK VPC connection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VpcConnectionApi.CreateVpcConnection(new CreateVpcConnectionRequest());
    // TODO: Handle 'response' of type CreateVpcConnectionResponse
}
catch (ApiException<CreateVpcConnectionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VpcConnectionApi.CreateVpcConnectionAsResult(new CreateVpcConnectionRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateVpcConnectionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateVpcConnectionRequest](src/AmazonMsk/Requests/VpcConnectionApi/CreateVpcConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateVpcConnectionResponse](src/AmazonMsk/Models/CreateVpcConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[CreateVpcConnectionError](src/AmazonMsk/Errors/CreateVpcConnectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateVpcConnectionResponse, CreateVpcConnectionError&gt;&gt; CreateVpcConnectionAsResult(CreateVpcConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteVpcConnectionResponse&gt; DeleteVpcConnection(DeleteVpcConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a MSK VPC connection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VpcConnectionApi.DeleteVpcConnection(new DeleteVpcConnectionRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type DeleteVpcConnectionResponse
}
catch (ApiException<DeleteVpcConnectionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VpcConnectionApi.DeleteVpcConnectionAsResult(new DeleteVpcConnectionRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteVpcConnectionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteVpcConnectionRequest](src/AmazonMsk/Requests/VpcConnectionApi/DeleteVpcConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteVpcConnectionResponse](src/AmazonMsk/Models/DeleteVpcConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DeleteVpcConnectionError](src/AmazonMsk/Errors/DeleteVpcConnectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteVpcConnectionResponse, DeleteVpcConnectionError&gt;&gt; DeleteVpcConnectionAsResult(DeleteVpcConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeVpcConnectionResponse&gt; DescribeVpcConnection(DescribeVpcConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a description of this MSK VPC connection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VpcConnectionApi.DescribeVpcConnection(new DescribeVpcConnectionRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeVpcConnectionResponse
}
catch (ApiException<DescribeVpcConnectionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VpcConnectionApi.DescribeVpcConnectionAsResult(new DescribeVpcConnectionRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeVpcConnectionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeVpcConnectionRequest](src/AmazonMsk/Requests/VpcConnectionApi/DescribeVpcConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeVpcConnectionResponse](src/AmazonMsk/Models/DescribeVpcConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DescribeVpcConnectionError](src/AmazonMsk/Errors/DescribeVpcConnectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeVpcConnectionResponse, DescribeVpcConnectionError&gt;&gt; DescribeVpcConnectionAsResult(DescribeVpcConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListVpcConnectionsResponse&gt; ListVpcConnections2(ListVpcConnections2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all the VPC connections in this Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VpcConnectionApi.ListVpcConnections2(new ListVpcConnections2Request());
    // TODO: Handle 'response' of type ListVpcConnectionsResponse
}
catch (ApiException<ListVpcConnections2Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VpcConnectionApi.ListVpcConnections2AsResult(new ListVpcConnections2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListVpcConnectionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVpcConnections2Request](src/AmazonMsk/Requests/VpcConnectionApi/ListVpcConnections2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListVpcConnectionsResponse](src/AmazonMsk/Models/ListVpcConnectionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListVpcConnections2Error](src/AmazonMsk/Errors/ListVpcConnections2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListVpcConnectionsResponse, ListVpcConnections2Error&gt;&gt; ListVpcConnections2AsResult(ListVpcConnections2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WorkerConfigurations

> Source: [WorkerConfigurations](src/AmazonMsk/Api/WorkerConfigurations.cs)

<details>
<summary><code>Task&lt;CreateWorkerConfigurationResponse&gt; CreateWorkerConfiguration(CreateWorkerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a worker configuration using the specified properties.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WorkerConfigurations.CreateWorkerConfiguration(new CreateWorkerConfigurationRequest());
    // TODO: Handle 'response' of type CreateWorkerConfigurationResponse
}
catch (ApiException<CreateWorkerConfigurationError> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WorkerConfigurations.CreateWorkerConfigurationAsResult(
    new CreateWorkerConfigurationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateWorkerConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWorkerConfigurationRequest](src/AmazonMsk/Requests/WorkerConfigurations/CreateWorkerConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateWorkerConfigurationResponse](src/AmazonMsk/Models/CreateWorkerConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[CreateWorkerConfigurationError](src/AmazonMsk/Errors/CreateWorkerConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateWorkerConfigurationResponse, CreateWorkerConfigurationError&gt;&gt; CreateWorkerConfigurationAsResult(CreateWorkerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteWorkerConfigurationResponse&gt; DeleteWorkerConfiguration(DeleteWorkerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified worker configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WorkerConfigurations.DeleteWorkerConfiguration(new DeleteWorkerConfigurationRequest
    {
        WorkerConfigurationArn = "some example string",
    });
    // TODO: Handle 'response' of type DeleteWorkerConfigurationResponse
}
catch (ApiException<DeleteWorkerConfigurationError> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WorkerConfigurations.DeleteWorkerConfigurationAsResult(new DeleteWorkerConfigurationRequest
{
    WorkerConfigurationArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteWorkerConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWorkerConfigurationRequest](src/AmazonMsk/Requests/WorkerConfigurations/DeleteWorkerConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteWorkerConfigurationResponse](src/AmazonMsk/Models/DeleteWorkerConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DeleteWorkerConfigurationError](src/AmazonMsk/Errors/DeleteWorkerConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteWorkerConfigurationResponse, DeleteWorkerConfigurationError&gt;&gt; DeleteWorkerConfigurationAsResult(DeleteWorkerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeWorkerConfigurationResponse&gt; DescribeWorkerConfiguration(DescribeWorkerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a worker configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WorkerConfigurations.DescribeWorkerConfiguration(new DescribeWorkerConfigurationRequest
    {
        WorkerConfigurationArn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeWorkerConfigurationResponse
}
catch (ApiException<DescribeWorkerConfigurationError> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WorkerConfigurations.DescribeWorkerConfigurationAsResult(
    new DescribeWorkerConfigurationRequest { WorkerConfigurationArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeWorkerConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeWorkerConfigurationRequest](src/AmazonMsk/Requests/WorkerConfigurations/DescribeWorkerConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeWorkerConfigurationResponse](src/AmazonMsk/Models/DescribeWorkerConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[DescribeWorkerConfigurationError](src/AmazonMsk/Errors/DescribeWorkerConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeWorkerConfigurationResponse, DescribeWorkerConfigurationError&gt;&gt; DescribeWorkerConfigurationAsResult(DescribeWorkerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListWorkerConfigurationsResponse&gt; ListWorkerConfigurations(ListWorkerConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all of the worker configurations in this account and Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WorkerConfigurations.ListWorkerConfigurations(new ListWorkerConfigurationsRequest());
    // TODO: Handle 'response' of type ListWorkerConfigurationsResponse
}
catch (ApiException<ListWorkerConfigurationsError> ex)
{
    if (ex.Error.TryGetKafkaconnectBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WorkerConfigurations.ListWorkerConfigurationsAsResult(new ListWorkerConfigurationsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListWorkerConfigurationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetKafkaconnectBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type KafkaconnectBadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWorkerConfigurationsRequest](src/AmazonMsk/Requests/WorkerConfigurations/ListWorkerConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListWorkerConfigurationsResponse](src/AmazonMsk/Models/ListWorkerConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMsk/Core/Exceptions/ApiException.cs)&lt;[ListWorkerConfigurationsError](src/AmazonMsk/Errors/ListWorkerConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListWorkerConfigurationsResponse, ListWorkerConfigurationsError&gt;&gt; ListWorkerConfigurationsAsResult(ListWorkerConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

