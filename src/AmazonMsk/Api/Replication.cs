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
using AmazonMsk.Requests.Replication;

namespace AmazonMsk.Api;

public sealed class Replication
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Replication(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Replicator
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateReplicatorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateReplicatorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates the replicator.
    /// </remarks>
    public Task<CreateReplicatorResponse> CreateReplicator(CreateReplicatorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/replication/v1/replicators"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateReplicatorResponse>(),
            CreateReplicatorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Replicator
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateReplicatorResponse"/> of <see cref="CreateReplicatorError"/> instance.</returns>
    /// <remarks>
    /// Creates the replicator.
    /// </remarks>
    public Task<ApiResult<CreateReplicatorResponse, CreateReplicatorError>> CreateReplicatorAsResult(CreateReplicatorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/replication/v1/replicators"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateReplicatorResponse>(),
            CreateReplicatorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Replicator
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteReplicatorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteReplicatorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a replicator.
    /// </remarks>
    public Task<DeleteReplicatorResponse> DeleteReplicator(DeleteReplicatorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/replication/v1/replicators/{ReplicatorArn}"),
            [new TemplateParam("ReplicatorArn", request.ReplicatorArn)],
            [new Param("currentVersion", request.CurrentVersion)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteReplicatorResponse>(),
            DeleteReplicatorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Replicator
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteReplicatorResponse"/> of <see cref="DeleteReplicatorError"/> instance.</returns>
    /// <remarks>
    /// Deletes a replicator.
    /// </remarks>
    public Task<ApiResult<DeleteReplicatorResponse, DeleteReplicatorError>> DeleteReplicatorAsResult(DeleteReplicatorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/replication/v1/replicators/{ReplicatorArn}"),
            [new TemplateParam("ReplicatorArn", request.ReplicatorArn)],
            [new Param("currentVersion", request.CurrentVersion)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteReplicatorResponse>(),
            DeleteReplicatorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Replicator
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeReplicatorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeReplicatorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes a replicator.
    /// </remarks>
    public Task<DescribeReplicatorResponse> DescribeReplicator(DescribeReplicatorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/replication/v1/replicators/{ReplicatorArn}"),
            [new TemplateParam("ReplicatorArn", request.ReplicatorArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeReplicatorResponse>(),
            DescribeReplicatorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Replicator
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeReplicatorResponse"/> of <see cref="DescribeReplicatorError"/> instance.</returns>
    /// <remarks>
    /// Describes a replicator.
    /// </remarks>
    public Task<ApiResult<DescribeReplicatorResponse, DescribeReplicatorError>> DescribeReplicatorAsResult(DescribeReplicatorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/replication/v1/replicators/{ReplicatorArn}"),
            [new TemplateParam("ReplicatorArn", request.ReplicatorArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeReplicatorResponse>(),
            DescribeReplicatorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Replicators
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListReplicatorsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListReplicatorsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the replicators.
    /// </remarks>
    public Task<ListReplicatorsResponse> ListReplicators(ListReplicatorsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/replication/v1/replicators"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("replicatorNameFilter", request.ReplicatorNameFilter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListReplicatorsResponse>(),
            ListReplicatorsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Replicators
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListReplicatorsResponse"/> of <see cref="ListReplicatorsError"/> instance.</returns>
    /// <remarks>
    /// Lists the replicators.
    /// </remarks>
    public Task<ApiResult<ListReplicatorsResponse, ListReplicatorsError>> ListReplicatorsAsResult(ListReplicatorsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/replication/v1/replicators"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("replicatorNameFilter", request.ReplicatorNameFilter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListReplicatorsResponse>(),
            ListReplicatorsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
