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
using AmazonMsk.Requests.Configurations;

namespace AmazonMsk.Api;

public sealed class Configurations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Configurations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new MSK configuration.
    /// </remarks>
    public Task<CreateConfigurationResponse> CreateConfiguration(CreateConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/configurations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateConfigurationResponse>(),
            CreateConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateConfigurationResponse"/> of <see cref="CreateConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Creates a new MSK configuration.
    /// </remarks>
    public Task<ApiResult<CreateConfigurationResponse, CreateConfigurationError>> CreateConfigurationAsResult(CreateConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/configurations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateConfigurationResponse>(),
            CreateConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an MSK Configuration.
    /// </remarks>
    public Task<DeleteConfigurationResponse> DeleteConfiguration(DeleteConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/configurations/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteConfigurationResponse>(),
            DeleteConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteConfigurationResponse"/> of <see cref="DeleteConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Deletes an MSK Configuration.
    /// </remarks>
    public Task<ApiResult<DeleteConfigurationResponse, DeleteConfigurationError>> DeleteConfigurationAsResult(DeleteConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/configurations/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteConfigurationResponse>(),
            DeleteConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a description of this MSK configuration.
    /// </remarks>
    public Task<DescribeConfigurationResponse> DescribeConfiguration(DescribeConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/configurations/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeConfigurationResponse>(),
            DescribeConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeConfigurationResponse"/> of <see cref="DescribeConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Returns a description of this MSK configuration.
    /// </remarks>
    public Task<ApiResult<DescribeConfigurationResponse, DescribeConfigurationError>> DescribeConfigurationAsResult(DescribeConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/configurations/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeConfigurationResponse>(),
            DescribeConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Configuration Revision
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeConfigurationRevisionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeConfigurationRevisionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a description of this revision of the configuration.
    /// </remarks>
    public Task<DescribeConfigurationRevisionResponse> DescribeConfigurationRevision(DescribeConfigurationRevisionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/configurations/{Arn}/revisions/{Revision}"),
            [new TemplateParam("Arn", request.Arn), new TemplateParam("Revision", request.Revision)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeConfigurationRevisionResponse>(),
            DescribeConfigurationRevisionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Configuration Revision
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeConfigurationRevisionResponse"/> of <see cref="DescribeConfigurationRevisionError"/> instance.</returns>
    /// <remarks>
    /// Returns a description of this revision of the configuration.
    /// </remarks>
    public Task<ApiResult<DescribeConfigurationRevisionResponse, DescribeConfigurationRevisionError>> DescribeConfigurationRevisionAsResult(DescribeConfigurationRevisionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/configurations/{Arn}/revisions/{Revision}"),
            [new TemplateParam("Arn", request.Arn), new TemplateParam("Revision", request.Revision)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeConfigurationRevisionResponse>(),
            DescribeConfigurationRevisionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Configuration Revisions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListConfigurationRevisionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConfigurationRevisionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all the MSK configurations in this Region.
    /// </remarks>
    public Task<ListConfigurationRevisionsResponse> ListConfigurationRevisions(ListConfigurationRevisionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/configurations/{Arn}/revisions"),
            [new TemplateParam("Arn", request.Arn)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConfigurationRevisionsResponse>(),
            ListConfigurationRevisionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Configuration Revisions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListConfigurationRevisionsResponse"/> of <see cref="ListConfigurationRevisionsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of all the MSK configurations in this Region.
    /// </remarks>
    public Task<ApiResult<ListConfigurationRevisionsResponse, ListConfigurationRevisionsError>> ListConfigurationRevisionsAsResult(ListConfigurationRevisionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/configurations/{Arn}/revisions"),
            [new TemplateParam("Arn", request.Arn)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConfigurationRevisionsResponse>(),
            ListConfigurationRevisionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListConfigurationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConfigurationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all the MSK configurations in this Region.
    /// </remarks>
    public Task<ListConfigurationsResponse> ListConfigurations(ListConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/configurations"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConfigurationsResponse>(),
            ListConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListConfigurationsResponse"/> of <see cref="ListConfigurationsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of all the MSK configurations in this Region.
    /// </remarks>
    public Task<ApiResult<ListConfigurationsResponse, ListConfigurationsError>> ListConfigurationsAsResult(ListConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/configurations"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConfigurationsResponse>(),
            ListConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Cluster Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateClusterConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateClusterConfiguration2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the cluster with the configuration that is specified in the request body.
    /// </remarks>
    public Task<UpdateClusterConfigurationResponse> UpdateClusterConfiguration2(UpdateClusterConfiguration2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/configuration"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateClusterConfigurationResponse>(),
            UpdateClusterConfiguration2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Cluster Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateClusterConfigurationResponse"/> of <see cref="UpdateClusterConfiguration2Error"/> instance.</returns>
    /// <remarks>
    /// Updates the cluster with the configuration that is specified in the request body.
    /// </remarks>
    public Task<ApiResult<UpdateClusterConfigurationResponse, UpdateClusterConfiguration2Error>> UpdateClusterConfiguration2AsResult(UpdateClusterConfiguration2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/clusters/{ClusterArn}/configuration"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateClusterConfigurationResponse>(),
            UpdateClusterConfiguration2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an MSK configuration.
    /// </remarks>
    public Task<UpdateConfigurationResponse> UpdateConfiguration(UpdateConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/configurations/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateConfigurationResponse>(),
            UpdateConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateConfigurationResponse"/> of <see cref="UpdateConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Updates an MSK configuration.
    /// </remarks>
    public Task<ApiResult<UpdateConfigurationResponse, UpdateConfigurationError>> UpdateConfigurationAsResult(UpdateConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/configurations/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateConfigurationResponse>(),
            UpdateConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
