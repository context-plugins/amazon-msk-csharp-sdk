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
using AmazonMsk.Requests.VpcConnectionApi;

namespace AmazonMsk.Api;

public sealed class VpcConnectionApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal VpcConnectionApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Vpc Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateVpcConnectionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateVpcConnectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new MSK VPC connection.
    /// </remarks>
    public Task<CreateVpcConnectionResponse> CreateVpcConnection(CreateVpcConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/vpc-connection"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateVpcConnectionResponse>(),
            CreateVpcConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Vpc Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateVpcConnectionResponse"/> of <see cref="CreateVpcConnectionError"/> instance.</returns>
    /// <remarks>
    /// Creates a new MSK VPC connection.
    /// </remarks>
    public Task<ApiResult<CreateVpcConnectionResponse, CreateVpcConnectionError>> CreateVpcConnectionAsResult(CreateVpcConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/vpc-connection"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateVpcConnectionResponse>(),
            CreateVpcConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Vpc Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteVpcConnectionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteVpcConnectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a MSK VPC connection.
    /// </remarks>
    public Task<DeleteVpcConnectionResponse> DeleteVpcConnection(DeleteVpcConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/vpc-connection/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteVpcConnectionResponse>(),
            DeleteVpcConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Vpc Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteVpcConnectionResponse"/> of <see cref="DeleteVpcConnectionError"/> instance.</returns>
    /// <remarks>
    /// Deletes a MSK VPC connection.
    /// </remarks>
    public Task<ApiResult<DeleteVpcConnectionResponse, DeleteVpcConnectionError>> DeleteVpcConnectionAsResult(DeleteVpcConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/vpc-connection/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteVpcConnectionResponse>(),
            DeleteVpcConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Vpc Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeVpcConnectionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeVpcConnectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a description of this MSK VPC connection.
    /// </remarks>
    public Task<DescribeVpcConnectionResponse> DescribeVpcConnection(DescribeVpcConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/vpc-connection/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeVpcConnectionResponse>(),
            DescribeVpcConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Vpc Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeVpcConnectionResponse"/> of <see cref="DescribeVpcConnectionError"/> instance.</returns>
    /// <remarks>
    /// Returns a description of this MSK VPC connection.
    /// </remarks>
    public Task<ApiResult<DescribeVpcConnectionResponse, DescribeVpcConnectionError>> DescribeVpcConnectionAsResult(DescribeVpcConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/vpc-connection/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeVpcConnectionResponse>(),
            DescribeVpcConnectionError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListVpcConnections2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all the VPC connections in this Region.
    /// </remarks>
    public Task<ListVpcConnectionsResponse> ListVpcConnections2(ListVpcConnections2Request request,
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
            ListVpcConnections2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Vpc Connections
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListVpcConnectionsResponse"/> of <see cref="ListVpcConnections2Error"/> instance.</returns>
    /// <remarks>
    /// Returns a list of all the VPC connections in this Region.
    /// </remarks>
    public Task<ApiResult<ListVpcConnectionsResponse, ListVpcConnections2Error>> ListVpcConnections2AsResult(ListVpcConnections2Request request,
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
            ListVpcConnections2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
