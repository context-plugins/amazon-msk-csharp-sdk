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
using AmazonMsk.Requests.Topics;

namespace AmazonMsk.Api;

public sealed class Topics
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Topics(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Topic
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateTopicResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateTopicError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a topic in the specified MSK cluster.
    /// </remarks>
    public Task<CreateTopicResponse> CreateTopic(CreateTopicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/topics"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateTopicResponse>(),
            CreateTopicError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Topic
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateTopicResponse"/> of <see cref="CreateTopicError"/> instance.</returns>
    /// <remarks>
    /// Creates a topic in the specified MSK cluster.
    /// </remarks>
    public Task<ApiResult<CreateTopicResponse, CreateTopicError>> CreateTopicAsResult(CreateTopicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/clusters/{ClusterArn}/topics"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateTopicResponse>(),
            CreateTopicError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Topic
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteTopicResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteTopicError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a topic in the specified MSK cluster.
    /// </remarks>
    public Task<DeleteTopicResponse> DeleteTopic(DeleteTopicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/topics/{TopicName}"),
            [new TemplateParam("ClusterArn", request.ClusterArn), new TemplateParam("TopicName", request.TopicName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteTopicResponse>(),
            DeleteTopicError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Topic
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteTopicResponse"/> of <see cref="DeleteTopicError"/> instance.</returns>
    /// <remarks>
    /// Deletes a topic in the specified MSK cluster.
    /// </remarks>
    public Task<ApiResult<DeleteTopicResponse, DeleteTopicError>> DeleteTopicAsResult(DeleteTopicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/clusters/{ClusterArn}/topics/{TopicName}"),
            [new TemplateParam("ClusterArn", request.ClusterArn), new TemplateParam("TopicName", request.TopicName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteTopicResponse>(),
            DeleteTopicError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Topic
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeTopicResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeTopicError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns topic details of this topic on a MSK cluster.
    /// </remarks>
    public Task<DescribeTopicResponse> DescribeTopic(DescribeTopicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/topics/{TopicName}"),
            [new TemplateParam("ClusterArn", request.ClusterArn), new TemplateParam("TopicName", request.TopicName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeTopicResponse>(),
            DescribeTopicError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Topic
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeTopicResponse"/> of <see cref="DescribeTopicError"/> instance.</returns>
    /// <remarks>
    /// Returns topic details of this topic on a MSK cluster.
    /// </remarks>
    public Task<ApiResult<DescribeTopicResponse, DescribeTopicError>> DescribeTopicAsResult(DescribeTopicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/clusters/{ClusterArn}/topics/{TopicName}"),
            [new TemplateParam("ClusterArn", request.ClusterArn), new TemplateParam("TopicName", request.TopicName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeTopicResponse>(),
            DescribeTopicError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Topics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTopicsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTopicsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List topics in a MSK cluster.
    /// </remarks>
    public Task<ListTopicsResponse> ListTopics(ListTopicsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/topics"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("topicNameFilter", request.TopicNameFilter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTopicsResponse>(),
            ListTopicsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Topics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListTopicsResponse"/> of <see cref="ListTopicsError"/> instance.</returns>
    /// <remarks>
    /// List topics in a MSK cluster.
    /// </remarks>
    public Task<ApiResult<ListTopicsResponse, ListTopicsError>> ListTopicsAsResult(ListTopicsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/clusters/{ClusterArn}/topics"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("topicNameFilter", request.TopicNameFilter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTopicsResponse>(),
            ListTopicsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Topic
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateTopicResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateTopicError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the configuration of the specified topic.
    /// </remarks>
    public Task<UpdateTopicResponse> UpdateTopic(UpdateTopicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/topics/{TopicName}"),
            [new TemplateParam("ClusterArn", request.ClusterArn), new TemplateParam("TopicName", request.TopicName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateTopicResponse>(),
            UpdateTopicError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Topic
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateTopicResponse"/> of <see cref="UpdateTopicError"/> instance.</returns>
    /// <remarks>
    /// Updates the configuration of the specified topic.
    /// </remarks>
    public Task<ApiResult<UpdateTopicResponse, UpdateTopicError>> UpdateTopicAsResult(UpdateTopicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/clusters/{ClusterArn}/topics/{TopicName}"),
            [new TemplateParam("ClusterArn", request.ClusterArn), new TemplateParam("TopicName", request.TopicName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateTopicResponse>(),
            UpdateTopicError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
