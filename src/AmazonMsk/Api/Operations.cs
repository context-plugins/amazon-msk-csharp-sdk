using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonMsk.Core;
using AmazonMsk.Core.Exceptions;
using AmazonMsk.Core.Models;
using AmazonMsk.Core.Request;
using AmazonMsk.Core.Response;
using AmazonMsk.Errors;
using AmazonMsk.Models;
using AmazonMsk.Requests.Operations;

namespace AmazonMsk.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Cluster Operation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeClusterOperationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeClusterOperationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a description of the cluster operation specified by the ARN.
    /// </remarks>
    public Task<DescribeClusterOperationResponse> DescribeClusterOperation(DescribeClusterOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/operations/{ClusterOperationArn}"),
            [new TemplateParam("ClusterOperationArn", request.ClusterOperationArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeClusterOperationResponse>(),
            DescribeClusterOperationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Cluster Operation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeClusterOperationResponse"/> of <see cref="DescribeClusterOperationError"/> instance.</returns>
    /// <remarks>
    /// Returns a description of the cluster operation specified by the ARN.
    /// </remarks>
    public Task<ApiResult<DescribeClusterOperationResponse, DescribeClusterOperationError>> DescribeClusterOperationAsResult(DescribeClusterOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/operations/{ClusterOperationArn}"),
            [new TemplateParam("ClusterOperationArn", request.ClusterOperationArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeClusterOperationResponse>(),
            DescribeClusterOperationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Cluster Operation V2
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeClusterOperationV2Response"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeClusterOperationV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a description of the cluster operation specified by the ARN.
    /// </remarks>
    public Task<DescribeClusterOperationV2Response> DescribeClusterOperationV2(DescribeClusterOperationV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/operations/{ClusterOperationArn}"),
            [new TemplateParam("ClusterOperationArn", request.ClusterOperationArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeClusterOperationV2Response>(),
            DescribeClusterOperationV2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Cluster Operation V2
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeClusterOperationV2Response"/> of <see cref="DescribeClusterOperationV2Error"/> instance.</returns>
    /// <remarks>
    /// Returns a description of the cluster operation specified by the ARN.
    /// </remarks>
    public Task<ApiResult<DescribeClusterOperationV2Response, DescribeClusterOperationV2Error>> DescribeClusterOperationV2AsResult(DescribeClusterOperationV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v2/operations/{ClusterOperationArn}"),
            [new TemplateParam("ClusterOperationArn", request.ClusterOperationArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeClusterOperationV2Response>(),
            DescribeClusterOperationV2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Connector Operation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeConnectorOperationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeConnectorOperationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about the specified connector's operations.
    /// </remarks>
    public Task<DescribeConnectorOperationResponse> DescribeConnectorOperation(DescribeConnectorOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectorOperations/{connectorOperationArn}"),
            [new TemplateParam("connectorOperationArn", request.ConnectorOperationArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeConnectorOperationResponse>(),
            DescribeConnectorOperationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Connector Operation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeConnectorOperationResponse"/> of <see cref="DescribeConnectorOperationError"/> instance.</returns>
    /// <remarks>
    /// Returns information about the specified connector's operations.
    /// </remarks>
    public Task<ApiResult<DescribeConnectorOperationResponse, DescribeConnectorOperationError>> DescribeConnectorOperationAsResult(DescribeConnectorOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectorOperations/{connectorOperationArn}"),
            [new TemplateParam("connectorOperationArn", request.ConnectorOperationArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeConnectorOperationResponse>(),
            DescribeConnectorOperationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Topic Partitions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeTopicPartitionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeTopicPartitionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns partition details of this topic on a MSK cluster.
    /// </remarks>
    public Task<DescribeTopicPartitionsResponse> DescribeTopicPartitions(DescribeTopicPartitionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/topics/{TopicName}/partitions"),
            [new TemplateParam("ClusterArn", request.ClusterArn), new TemplateParam("TopicName", request.TopicName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeTopicPartitionsResponse>(),
            DescribeTopicPartitionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Topic Partitions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeTopicPartitionsResponse"/> of <see cref="DescribeTopicPartitionsError"/> instance.</returns>
    /// <remarks>
    /// Returns partition details of this topic on a MSK cluster.
    /// </remarks>
    public Task<ApiResult<DescribeTopicPartitionsResponse, DescribeTopicPartitionsError>> DescribeTopicPartitionsAsResult(DescribeTopicPartitionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/clusters/{ClusterArn}/topics/{TopicName}/partitions"),
            [new TemplateParam("ClusterArn", request.ClusterArn), new TemplateParam("TopicName", request.TopicName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeTopicPartitionsResponse>(),
            DescribeTopicPartitionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Client Vpc Connections
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListClientVpcConnectionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListClientVpcConnectionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all the VPC connections in this Region.
    /// </remarks>
    public Task<ListClientVpcConnectionsResponse> ListClientVpcConnections(ListClientVpcConnectionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/client-vpc-connections"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListClientVpcConnectionsResponse>(),
            ListClientVpcConnectionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Client Vpc Connections
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListClientVpcConnectionsResponse"/> of <see cref="ListClientVpcConnectionsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of all the VPC connections in this Region.
    /// </remarks>
    public Task<ApiResult<ListClientVpcConnectionsResponse, ListClientVpcConnectionsError>> ListClientVpcConnectionsAsResult(ListClientVpcConnectionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/clusters/{ClusterArn}/client-vpc-connections"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListClientVpcConnectionsResponse>(),
            ListClientVpcConnectionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Cluster Operations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListClusterOperationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListClusterOperations2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all the operations that have been performed on the specified MSK cluster.
    /// </remarks>
    public Task<ListClusterOperationsResponse> ListClusterOperations2(ListClusterOperations2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/operations"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListClusterOperationsResponse>(),
            ListClusterOperations2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Cluster Operations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListClusterOperationsResponse"/> of <see cref="ListClusterOperations2Error"/> instance.</returns>
    /// <remarks>
    /// Returns a list of all the operations that have been performed on the specified MSK cluster.
    /// </remarks>
    public Task<ApiResult<ListClusterOperationsResponse, ListClusterOperations2Error>> ListClusterOperations2AsResult(ListClusterOperations2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/clusters/{ClusterArn}/operations"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListClusterOperationsResponse>(),
            ListClusterOperations2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Cluster Operations V2
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListClusterOperationsV2Response"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListClusterOperationsV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all the operations that have been performed on the specified MSK cluster.
    /// </remarks>
    public Task<ListClusterOperationsV2Response> ListClusterOperationsV2(ListClusterOperationsV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/clusters/{ClusterArn}/operations"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListClusterOperationsV2Response>(),
            ListClusterOperationsV2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Cluster Operations V2
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListClusterOperationsV2Response"/> of <see cref="ListClusterOperationsV2Error"/> instance.</returns>
    /// <remarks>
    /// Returns a list of all the operations that have been performed on the specified MSK cluster.
    /// </remarks>
    public Task<ApiResult<ListClusterOperationsV2Response, ListClusterOperationsV2Error>> ListClusterOperationsV2AsResult(ListClusterOperationsV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/api/v2/clusters/{ClusterArn}/operations"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListClusterOperationsV2Response>(),
            ListClusterOperationsV2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Connector Operations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListConnectorOperationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConnectorOperationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists information about a connector's operation(s).
    /// </remarks>
    public Task<ListConnectorOperationsResponse> ListConnectorOperations(ListConnectorOperationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectors/{connectorArn}/operations"),
            [new TemplateParam("connectorArn", request.ConnectorArn)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConnectorOperationsResponse>(),
            ListConnectorOperationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Connector Operations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListConnectorOperationsResponse"/> of <see cref="ListConnectorOperationsError"/> instance.</returns>
    /// <remarks>
    /// Lists information about a connector's operation(s).
    /// </remarks>
    public Task<ApiResult<ListConnectorOperationsResponse, ListConnectorOperationsError>> ListConnectorOperationsAsResult(ListConnectorOperationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectors/{connectorArn}/operations"),
            [new TemplateParam("connectorArn", request.ConnectorArn)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConnectorOperationsResponse>(),
            ListConnectorOperationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Vpc Connections
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListVpcConnectionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListVpcConnectionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all the VPC connections in this Region.
    /// </remarks>
    public Task<ListVpcConnectionsResponse> ListVpcConnections(ListVpcConnectionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/vpc-connections"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListVpcConnectionsResponse>(),
            ListVpcConnectionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Vpc Connections
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListVpcConnectionsResponse"/> of <see cref="ListVpcConnectionsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of all the VPC connections in this Region.
    /// </remarks>
    public Task<ApiResult<ListVpcConnectionsResponse, ListVpcConnectionsError>> ListVpcConnectionsAsResult(ListVpcConnectionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/vpc-connections"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListVpcConnectionsResponse>(),
            ListVpcConnectionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pause Connector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PauseConnectorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PauseConnectorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Pauses the specified connector. The operation runs asynchronously. To track the pause, pass the connector operation ARN from the response to DescribeConnectorOperation.
    /// </remarks>
    public Task<PauseConnectorResponse> PauseConnector(PauseConnectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectors/{connectorArn}/pause"),
            [new TemplateParam("connectorArn", request.ConnectorArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<PauseConnectorResponse>(),
            PauseConnectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pause Connector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PauseConnectorResponse"/> of <see cref="PauseConnectorError"/> instance.</returns>
    /// <remarks>
    /// Pauses the specified connector. The operation runs asynchronously. To track the pause, pass the connector operation ARN from the response to DescribeConnectorOperation.
    /// </remarks>
    public Task<ApiResult<PauseConnectorResponse, PauseConnectorError>> PauseConnectorAsResult(PauseConnectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectors/{connectorArn}/pause"),
            [new TemplateParam("connectorArn", request.ConnectorArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<PauseConnectorResponse>(),
            PauseConnectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reject Client Vpc Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RejectClientVpcConnectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns empty response.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> RejectClientVpcConnection(RejectClientVpcConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/client-vpc-connection"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RejectClientVpcConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reject Client Vpc Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="RejectClientVpcConnectionError"/> instance.</returns>
    /// <remarks>
    /// Returns empty response.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, RejectClientVpcConnectionError>> RejectClientVpcConnectionAsResult(RejectClientVpcConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/clusters/{ClusterArn}/client-vpc-connection"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RejectClientVpcConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Restart Connector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RestartConnectorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RestartConnectorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Restarts the specified connector. By default, this operation restarts the connector and all of its tasks. This operation is asynchronous and returns a connector operation ARN that you can pass to DescribeConnectorOperation to track the state of the restart.
    /// </remarks>
    public Task<RestartConnectorResponse> RestartConnector(RestartConnectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectors/{connectorArn}/restart"),
            [new TemplateParam("connectorArn", request.ConnectorArn)],
            [new Param("onlyFailedTasks", request.OnlyFailedTasks)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<RestartConnectorResponse>(),
            RestartConnectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Restart Connector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RestartConnectorResponse"/> of <see cref="RestartConnectorError"/> instance.</returns>
    /// <remarks>
    /// Restarts the specified connector. By default, this operation restarts the connector and all of its tasks. This operation is asynchronous and returns a connector operation ARN that you can pass to DescribeConnectorOperation to track the state of the restart.
    /// </remarks>
    public Task<ApiResult<RestartConnectorResponse, RestartConnectorError>> RestartConnectorAsResult(RestartConnectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectors/{connectorArn}/restart"),
            [new TemplateParam("connectorArn", request.ConnectorArn)],
            [new Param("onlyFailedTasks", request.OnlyFailedTasks)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<RestartConnectorResponse>(),
            RestartConnectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resume Connector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ResumeConnectorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ResumeConnectorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Resumes the specified paused connector. The operation runs asynchronously. To track the resume, pass the connector operation ARN from the response to DescribeConnectorOperation.
    /// </remarks>
    public Task<ResumeConnectorResponse> ResumeConnector(ResumeConnectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectors/{connectorArn}/resume"),
            [new TemplateParam("connectorArn", request.ConnectorArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<ResumeConnectorResponse>(),
            ResumeConnectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resume Connector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ResumeConnectorResponse"/> of <see cref="ResumeConnectorError"/> instance.</returns>
    /// <remarks>
    /// Resumes the specified paused connector. The operation runs asynchronously. To track the resume, pass the connector operation ARN from the response to DescribeConnectorOperation.
    /// </remarks>
    public Task<ApiResult<ResumeConnectorResponse, ResumeConnectorError>> ResumeConnectorAsResult(ResumeConnectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectors/{connectorArn}/resume"),
            [new TemplateParam("connectorArn", request.ConnectorArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<ResumeConnectorResponse>(),
            ResumeConnectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Rebalancing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateRebalancingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRebalancingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Use this resource to update the intelligent rebalancing status of an Amazon MSK Provisioned cluster with Express brokers.
    /// </remarks>
    public Task<UpdateRebalancingResponse> UpdateRebalancing(UpdateRebalancingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/rebalancing"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRebalancingResponse>(),
            UpdateRebalancingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Rebalancing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateRebalancingResponse"/> of <see cref="UpdateRebalancingError"/> instance.</returns>
    /// <remarks>
    /// Use this resource to update the intelligent rebalancing status of an Amazon MSK Provisioned cluster with Express brokers.
    /// </remarks>
    public Task<ApiResult<UpdateRebalancingResponse, UpdateRebalancingError>> UpdateRebalancingAsResult(UpdateRebalancingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/clusters/{ClusterArn}/rebalancing"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRebalancingResponse>(),
            UpdateRebalancingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Replication Info
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateReplicationInfoResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateReplicationInfoError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates replication info of a replicator.
    /// </remarks>
    public Task<UpdateReplicationInfoResponse> UpdateReplicationInfo(UpdateReplicationInfoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/replication/v1/replicators/{ReplicatorArn}/replication-info"),
            [new TemplateParam("ReplicatorArn", request.ReplicatorArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateReplicationInfoResponse>(),
            UpdateReplicationInfoError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Replication Info
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateReplicationInfoResponse"/> of <see cref="UpdateReplicationInfoError"/> instance.</returns>
    /// <remarks>
    /// Updates replication info of a replicator.
    /// </remarks>
    public Task<ApiResult<UpdateReplicationInfoResponse, UpdateReplicationInfoError>> UpdateReplicationInfoAsResult(UpdateReplicationInfoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/replication/v1/replicators/{ReplicatorArn}/replication-info"),
            [new TemplateParam("ReplicatorArn", request.ReplicatorArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateReplicationInfoResponse>(),
            UpdateReplicationInfoError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
