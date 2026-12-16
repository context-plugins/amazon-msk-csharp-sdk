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
using AmazonMsk.Requests.WorkerConfigurations;

namespace AmazonMsk.Api;

public sealed class WorkerConfigurations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal WorkerConfigurations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Worker Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateWorkerConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateWorkerConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a worker configuration using the specified properties.
    /// </remarks>
    public Task<CreateWorkerConfigurationResponse> CreateWorkerConfiguration(CreateWorkerConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/worker-configurations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateWorkerConfigurationResponse>(),
            CreateWorkerConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Worker Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateWorkerConfigurationResponse"/> of <see cref="CreateWorkerConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Creates a worker configuration using the specified properties.
    /// </remarks>
    public Task<ApiResult<CreateWorkerConfigurationResponse, CreateWorkerConfigurationError>> CreateWorkerConfigurationAsResult(CreateWorkerConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/worker-configurations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateWorkerConfigurationResponse>(),
            CreateWorkerConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Worker Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteWorkerConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteWorkerConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified worker configuration.
    /// </remarks>
    public Task<DeleteWorkerConfigurationResponse> DeleteWorkerConfiguration(DeleteWorkerConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/worker-configurations/{workerConfigurationArn}"),
            [new TemplateParam("workerConfigurationArn", request.WorkerConfigurationArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteWorkerConfigurationResponse>(),
            DeleteWorkerConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Worker Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteWorkerConfigurationResponse"/> of <see cref="DeleteWorkerConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Deletes the specified worker configuration.
    /// </remarks>
    public Task<ApiResult<DeleteWorkerConfigurationResponse, DeleteWorkerConfigurationError>> DeleteWorkerConfigurationAsResult(DeleteWorkerConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/worker-configurations/{workerConfigurationArn}"),
            [new TemplateParam("workerConfigurationArn", request.WorkerConfigurationArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteWorkerConfigurationResponse>(),
            DeleteWorkerConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Worker Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeWorkerConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeWorkerConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a worker configuration.
    /// </remarks>
    public Task<DescribeWorkerConfigurationResponse> DescribeWorkerConfiguration(DescribeWorkerConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/worker-configurations/{workerConfigurationArn}"),
            [new TemplateParam("workerConfigurationArn", request.WorkerConfigurationArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeWorkerConfigurationResponse>(),
            DescribeWorkerConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Worker Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeWorkerConfigurationResponse"/> of <see cref="DescribeWorkerConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a worker configuration.
    /// </remarks>
    public Task<ApiResult<DescribeWorkerConfigurationResponse, DescribeWorkerConfigurationError>> DescribeWorkerConfigurationAsResult(DescribeWorkerConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/worker-configurations/{workerConfigurationArn}"),
            [new TemplateParam("workerConfigurationArn", request.WorkerConfigurationArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeWorkerConfigurationResponse>(),
            DescribeWorkerConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Worker Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListWorkerConfigurationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWorkerConfigurationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all of the worker configurations in this account and Region.
    /// </remarks>
    public Task<ListWorkerConfigurationsResponse> ListWorkerConfigurations(ListWorkerConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/worker-configurations"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("namePrefix", request.NamePrefix),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListWorkerConfigurationsResponse>(),
            ListWorkerConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Worker Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListWorkerConfigurationsResponse"/> of <see cref="ListWorkerConfigurationsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of all of the worker configurations in this account and Region.
    /// </remarks>
    public Task<ApiResult<ListWorkerConfigurationsResponse, ListWorkerConfigurationsError>> ListWorkerConfigurationsAsResult(ListWorkerConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/worker-configurations"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("namePrefix", request.NamePrefix),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListWorkerConfigurationsResponse>(),
            ListWorkerConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
