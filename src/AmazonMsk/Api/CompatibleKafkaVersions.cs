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
using AmazonMsk.Requests.CompatibleKafkaVersions;

namespace AmazonMsk.Api;

public sealed class CompatibleKafkaVersions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CompatibleKafkaVersions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Compatible Kafka Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCompatibleKafkaVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCompatibleKafkaVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the Apache Kafka versions to which you can update the MSK cluster.
    /// </remarks>
    public Task<GetCompatibleKafkaVersionsResponse> GetCompatibleKafkaVersions(GetCompatibleKafkaVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/compatible-kafka-versions"),
            [],
            [new Param("clusterArn", request.ClusterArn)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCompatibleKafkaVersionsResponse>(),
            GetCompatibleKafkaVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Compatible Kafka Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCompatibleKafkaVersionsResponse"/> of <see cref="GetCompatibleKafkaVersionsError"/> instance.</returns>
    /// <remarks>
    /// Gets the Apache Kafka versions to which you can update the MSK cluster.
    /// </remarks>
    public Task<ApiResult<GetCompatibleKafkaVersionsResponse, GetCompatibleKafkaVersionsError>> GetCompatibleKafkaVersionsAsResult(GetCompatibleKafkaVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/compatible-kafka-versions"),
            [],
            [new Param("clusterArn", request.ClusterArn)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCompatibleKafkaVersionsResponse>(),
            GetCompatibleKafkaVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
