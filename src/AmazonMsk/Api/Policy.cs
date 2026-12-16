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
using AmazonMsk.Requests.Policy;

namespace AmazonMsk.Api;

public sealed class Policy
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Policy(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Cluster Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteClusterPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the MSK cluster policy specified by the Amazon Resource Name (ARN) in the request.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteClusterPolicy(DeleteClusterPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/policy"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteClusterPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Cluster Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteClusterPolicyError"/> instance.</returns>
    /// <remarks>
    /// Deletes the MSK cluster policy specified by the Amazon Resource Name (ARN) in the request.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteClusterPolicyError>> DeleteClusterPolicyAsResult(DeleteClusterPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/clusters/{ClusterArn}/policy"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteClusterPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Cluster Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClusterPolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetClusterPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the MSK cluster policy specified by the Amazon Resource Name (ARN) in the request.
    /// </remarks>
    public Task<GetClusterPolicyResponse> GetClusterPolicy(GetClusterPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/policy"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClusterPolicyResponse>(),
            GetClusterPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Cluster Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetClusterPolicyResponse"/> of <see cref="GetClusterPolicyError"/> instance.</returns>
    /// <remarks>
    /// Get the MSK cluster policy specified by the Amazon Resource Name (ARN) in the request.
    /// </remarks>
    public Task<ApiResult<GetClusterPolicyResponse, GetClusterPolicyError>> GetClusterPolicyAsResult(GetClusterPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/clusters/{ClusterArn}/policy"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClusterPolicyResponse>(),
            GetClusterPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Cluster Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutClusterPolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutClusterPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates or updates the MSK cluster policy specified by the cluster Amazon Resource Name (ARN) in the request.
    /// </remarks>
    public Task<PutClusterPolicyResponse> PutClusterPolicy(PutClusterPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/policy"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutClusterPolicyResponse>(),
            PutClusterPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Cluster Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PutClusterPolicyResponse"/> of <see cref="PutClusterPolicyError"/> instance.</returns>
    /// <remarks>
    /// Creates or updates the MSK cluster policy specified by the cluster Amazon Resource Name (ARN) in the request.
    /// </remarks>
    public Task<ApiResult<PutClusterPolicyResponse, PutClusterPolicyError>> PutClusterPolicyAsResult(PutClusterPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/clusters/{ClusterArn}/policy"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutClusterPolicyResponse>(),
            PutClusterPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
