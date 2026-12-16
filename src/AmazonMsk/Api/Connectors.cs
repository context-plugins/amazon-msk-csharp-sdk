using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonMsk.Core;
using AmazonMsk.Core.Exceptions;
using AmazonMsk.Core.Models;
using AmazonMsk.Core.Request;
using AmazonMsk.Core.Response;
using AmazonMsk.Errors;
using AmazonMsk.Models;
using AmazonMsk.Requests.Connectors;

namespace AmazonMsk.Api;

public sealed class Connectors
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Connectors(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Connector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateConnectorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateConnectorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a connector using the specified properties.
    /// </remarks>
    public Task<CreateConnectorResponse> CreateConnector(CreateConnectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectors"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateConnectorResponse>(),
            CreateConnectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Connector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateConnectorResponse"/> of <see cref="CreateConnectorError"/> instance.</returns>
    /// <remarks>
    /// Creates a connector using the specified properties.
    /// </remarks>
    public Task<ApiResult<CreateConnectorResponse, CreateConnectorError>> CreateConnectorAsResult(CreateConnectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectors"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateConnectorResponse>(),
            CreateConnectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Connector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteConnectorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteConnectorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified connector.
    /// </remarks>
    public Task<DeleteConnectorResponse> DeleteConnector(DeleteConnectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectors/{connectorArn}"),
            [new TemplateParam("connectorArn", request.ConnectorArn)],
            [new Param("currentVersion", request.CurrentVersion)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteConnectorResponse>(),
            DeleteConnectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Connector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteConnectorResponse"/> of <see cref="DeleteConnectorError"/> instance.</returns>
    /// <remarks>
    /// Deletes the specified connector.
    /// </remarks>
    public Task<ApiResult<DeleteConnectorResponse, DeleteConnectorError>> DeleteConnectorAsResult(DeleteConnectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectors/{connectorArn}"),
            [new TemplateParam("connectorArn", request.ConnectorArn)],
            [new Param("currentVersion", request.CurrentVersion)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteConnectorResponse>(),
            DeleteConnectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Connector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeConnectorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeConnectorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns summary information about the connector.
    /// </remarks>
    public Task<DescribeConnectorResponse> DescribeConnector(DescribeConnectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectors/{connectorArn}"),
            [new TemplateParam("connectorArn", request.ConnectorArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeConnectorResponse>(),
            DescribeConnectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Connector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeConnectorResponse"/> of <see cref="DescribeConnectorError"/> instance.</returns>
    /// <remarks>
    /// Returns summary information about the connector.
    /// </remarks>
    public Task<ApiResult<DescribeConnectorResponse, DescribeConnectorError>> DescribeConnectorAsResult(DescribeConnectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectors/{connectorArn}"),
            [new TemplateParam("connectorArn", request.ConnectorArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeConnectorResponse>(),
            DescribeConnectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Connectors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListConnectorsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConnectorsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all the connectors in this account and Region. The list is limited to connectors whose name starts with the specified prefix. The response also includes a description of each of the listed connectors.
    /// </remarks>
    public Task<ListConnectorsResponse> ListConnectors(ListConnectorsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectors"),
            [],
            [
                new Param("connectorNamePrefix", request.ConnectorNamePrefix),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConnectorsResponse>(),
            ListConnectorsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Connectors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListConnectorsResponse"/> of <see cref="ListConnectorsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of all the connectors in this account and Region. The list is limited to connectors whose name starts with the specified prefix. The response also includes a description of each of the listed connectors.
    /// </remarks>
    public Task<ApiResult<ListConnectorsResponse, ListConnectorsError>> ListConnectorsAsResult(ListConnectorsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectors"),
            [],
            [
                new Param("connectorNamePrefix", request.ConnectorNamePrefix),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConnectorsResponse>(),
            ListConnectorsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Connector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateConnectorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateConnectorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the specified connector. In the request body, you can update either the connector's worker setting or its connector configuration, but not both in the same request. To update the worker setting, specify one or more of capacity, plugins, workerConfiguration, or useDefaultWorkerConfiguration. To update the connector configuration, specify only connectorConfiguration.
    /// </remarks>
    public Task<UpdateConnectorResponse> UpdateConnector(UpdateConnectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectors/{connectorArn}"),
            [new TemplateParam("connectorArn", request.ConnectorArn)],
            [new Param("currentVersion", request.CurrentVersion)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateConnectorResponse>(),
            UpdateConnectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Connector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateConnectorResponse"/> of <see cref="UpdateConnectorError"/> instance.</returns>
    /// <remarks>
    /// Updates the specified connector. In the request body, you can update either the connector's worker setting or its connector configuration, but not both in the same request. To update the worker setting, specify one or more of capacity, plugins, workerConfiguration, or useDefaultWorkerConfiguration. To update the connector configuration, specify only connectorConfiguration.
    /// </remarks>
    public Task<ApiResult<UpdateConnectorResponse, UpdateConnectorError>> UpdateConnectorAsResult(UpdateConnectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/connectors/{connectorArn}"),
            [new TemplateParam("connectorArn", request.ConnectorArn)],
            [new Param("currentVersion", request.CurrentVersion)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateConnectorResponse>(),
            UpdateConnectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
