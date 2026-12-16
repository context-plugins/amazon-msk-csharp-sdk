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
using AmazonMsk.Requests.CustomPlugins;

namespace AmazonMsk.Api;

public sealed class CustomPlugins
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CustomPlugins(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Custom Plugin
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateCustomPluginResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCustomPluginError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a custom plugin using the specified properties.
    /// </remarks>
    public Task<CreateCustomPluginResponse> CreateCustomPlugin(CreateCustomPluginRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/custom-plugins"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCustomPluginResponse>(),
            CreateCustomPluginError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Custom Plugin
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateCustomPluginResponse"/> of <see cref="CreateCustomPluginError"/> instance.</returns>
    /// <remarks>
    /// Creates a custom plugin using the specified properties.
    /// </remarks>
    public Task<ApiResult<CreateCustomPluginResponse, CreateCustomPluginError>> CreateCustomPluginAsResult(CreateCustomPluginRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/custom-plugins"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCustomPluginResponse>(),
            CreateCustomPluginError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Custom Plugin
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteCustomPluginResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCustomPluginError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a custom plugin.
    /// </remarks>
    public Task<DeleteCustomPluginResponse> DeleteCustomPlugin(DeleteCustomPluginRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/custom-plugins/{customPluginArn}"),
            [new TemplateParam("customPluginArn", request.CustomPluginArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteCustomPluginResponse>(),
            DeleteCustomPluginError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Custom Plugin
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteCustomPluginResponse"/> of <see cref="DeleteCustomPluginError"/> instance.</returns>
    /// <remarks>
    /// Deletes a custom plugin.
    /// </remarks>
    public Task<ApiResult<DeleteCustomPluginResponse, DeleteCustomPluginError>> DeleteCustomPluginAsResult(DeleteCustomPluginRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/custom-plugins/{customPluginArn}"),
            [new TemplateParam("customPluginArn", request.CustomPluginArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteCustomPluginResponse>(),
            DeleteCustomPluginError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Custom Plugin
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeCustomPluginResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeCustomPluginError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A summary description of the custom plugin.
    /// </remarks>
    public Task<DescribeCustomPluginResponse> DescribeCustomPlugin(DescribeCustomPluginRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/custom-plugins/{customPluginArn}"),
            [new TemplateParam("customPluginArn", request.CustomPluginArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeCustomPluginResponse>(),
            DescribeCustomPluginError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Custom Plugin
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeCustomPluginResponse"/> of <see cref="DescribeCustomPluginError"/> instance.</returns>
    /// <remarks>
    /// A summary description of the custom plugin.
    /// </remarks>
    public Task<ApiResult<DescribeCustomPluginResponse, DescribeCustomPluginError>> DescribeCustomPluginAsResult(DescribeCustomPluginRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/custom-plugins/{customPluginArn}"),
            [new TemplateParam("customPluginArn", request.CustomPluginArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeCustomPluginResponse>(),
            DescribeCustomPluginError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Custom Plugins
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCustomPluginsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCustomPluginsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all of the custom plugins in this account and Region.
    /// </remarks>
    public Task<ListCustomPluginsResponse> ListCustomPlugins(ListCustomPluginsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/custom-plugins"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("namePrefix", request.NamePrefix),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCustomPluginsResponse>(),
            ListCustomPluginsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Custom Plugins
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCustomPluginsResponse"/> of <see cref="ListCustomPluginsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of all of the custom plugins in this account and Region.
    /// </remarks>
    public Task<ApiResult<ListCustomPluginsResponse, ListCustomPluginsError>> ListCustomPluginsAsResult(ListCustomPluginsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultManagedStreamingForKafkaConnectorsApi("/v1/custom-plugins"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("namePrefix", request.NamePrefix),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCustomPluginsResponse>(),
            ListCustomPluginsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
