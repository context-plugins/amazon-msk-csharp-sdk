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
using AmazonMsk.Requests.Clusters;

namespace AmazonMsk.Api;

public sealed class Clusters
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Clusters(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Associate Scram Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchAssociateScramSecretResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchAssociateScramSecretError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates one or more Scram Secrets with an Amazon MSK cluster.
    /// </remarks>
    public Task<BatchAssociateScramSecretResponse> BatchAssociateScramSecret(BatchAssociateScramSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/scram-secrets"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchAssociateScramSecretResponse>(),
            BatchAssociateScramSecretError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Disassociate Scram Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchDisassociateScramSecretResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchDisassociateScramSecretError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates one or more Scram Secrets from an Amazon MSK cluster.
    /// </remarks>
    public Task<BatchDisassociateScramSecretResponse> BatchDisassociateScramSecret(BatchDisassociateScramSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/scram-secrets"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDisassociateScramSecretResponse>(),
            BatchDisassociateScramSecretError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Cluster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateClusterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateClusterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new MSK cluster.
    /// </remarks>
    public Task<CreateClusterResponse> CreateCluster(CreateClusterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateClusterResponse>(),
            CreateClusterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Cluster V2
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateClusterV2Response"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateClusterV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new MSK cluster.
    /// </remarks>
    public Task<CreateClusterV2Response> CreateClusterV2(CreateClusterV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/clusters"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateClusterV2Response>(),
            CreateClusterV2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Cluster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteClusterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteClusterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the MSK cluster specified by the Amazon Resource Name (ARN) in the request.
    /// </remarks>
    public Task<DeleteClusterResponse> DeleteCluster(DeleteClusterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [new Param("currentVersion", request.CurrentVersion)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteClusterResponse>(),
            DeleteClusterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Cluster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeClusterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeClusterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a description of the MSK cluster whose Amazon Resource Name (ARN) is specified in the request.
    /// </remarks>
    public Task<DescribeClusterResponse> DescribeCluster(DescribeClusterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeClusterResponse>(),
            DescribeClusterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Cluster V2
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeClusterV2Response"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeClusterV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a description of the MSK cluster whose Amazon Resource Name (ARN) is specified in the request.
    /// </remarks>
    public Task<DescribeClusterV2Response> DescribeClusterV2(DescribeClusterV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/clusters/{ClusterArn}"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeClusterV2Response>(),
            DescribeClusterV2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Bootstrap Brokers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetBootstrapBrokersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBootstrapBrokersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of brokers that a client application can use to bootstrap. This list doesn't necessarily include all of the brokers in the cluster. The following Python 3.6 example shows how you can use the Amazon Resource Name (ARN) of a cluster to get its bootstrap brokers. If you don't know the ARN of your cluster, you can use the ListClusters operation to get the ARNs of all the clusters in this account and Region.
    /// </remarks>
    public Task<GetBootstrapBrokersResponse> GetBootstrapBrokers(GetBootstrapBrokersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/bootstrap-brokers"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetBootstrapBrokersResponse>(),
            GetBootstrapBrokersError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListClusterOperationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all the operations that have been performed on the specified MSK cluster.
    /// </remarks>
    public Task<ListClusterOperationsResponse> ListClusterOperations(ListClusterOperationsRequest request,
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
            ListClusterOperationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Clusters
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListClustersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListClustersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all the MSK clusters in the current Region.
    /// </remarks>
    public Task<ListClustersResponse> ListClusters(ListClustersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters"),
            [],
            [
                new Param("clusterNameFilter", request.ClusterNameFilter),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListClustersResponse>(),
            ListClustersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Clusters V2
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListClustersV2Response"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListClustersV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all the MSK clusters in the current Region.
    /// </remarks>
    public Task<ListClustersV2Response> ListClustersV2(ListClustersV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/clusters"),
            [],
            [
                new Param("clusterNameFilter", request.ClusterNameFilter),
                new Param("clusterTypeFilter", request.ClusterTypeFilter),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListClustersV2Response>(),
            ListClustersV2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Nodes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNodesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNodesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of the broker nodes in the cluster.
    /// </remarks>
    public Task<ListNodesResponse> ListNodes(ListNodesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/nodes"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListNodesResponse>(),
            ListNodesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Scram Secrets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListScramSecretsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListScramSecretsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of the Scram Secrets associated with an Amazon MSK cluster.
    /// </remarks>
    public Task<ListScramSecretsResponse> ListScramSecrets(ListScramSecretsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/scram-secrets"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListScramSecretsResponse>(),
            ListScramSecretsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reboot Broker
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RebootBrokerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RebootBrokerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Reboots brokers.
    /// </remarks>
    public Task<RebootBrokerResponse> RebootBroker(RebootBrokerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/reboot-broker"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RebootBrokerResponse>(),
            RebootBrokerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Broker Count
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateBrokerCountResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateBrokerCountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the number of broker nodes in the cluster.
    /// </remarks>
    public Task<UpdateBrokerCountResponse> UpdateBrokerCount(UpdateBrokerCountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/nodes/count"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateBrokerCountResponse>(),
            UpdateBrokerCountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Broker Storage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateBrokerStorageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateBrokerStorageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the EBS storage associated with MSK brokers.
    /// </remarks>
    public Task<UpdateBrokerStorageResponse> UpdateBrokerStorage(UpdateBrokerStorageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/nodes/storage"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateBrokerStorageResponse>(),
            UpdateBrokerStorageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Broker Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateBrokerTypeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateBrokerTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates EC2 instance type.
    /// </remarks>
    public Task<UpdateBrokerTypeResponse> UpdateBrokerType(UpdateBrokerTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/nodes/type"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateBrokerTypeResponse>(),
            UpdateBrokerTypeError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateClusterConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the cluster with the configuration that is specified in the request body.
    /// </remarks>
    public Task<UpdateClusterConfigurationResponse> UpdateClusterConfiguration(UpdateClusterConfigurationRequest request,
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
            UpdateClusterConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Cluster Kafka Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateClusterKafkaVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateClusterKafkaVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the Apache Kafka version for the cluster.
    /// </remarks>
    public Task<UpdateClusterKafkaVersionResponse> UpdateClusterKafkaVersion(UpdateClusterKafkaVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/version"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateClusterKafkaVersionResponse>(),
            UpdateClusterKafkaVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Connectivity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateConnectivityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateConnectivityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the cluster's connectivity configuration.
    /// </remarks>
    public Task<UpdateConnectivityResponse> UpdateConnectivity(UpdateConnectivityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/connectivity"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateConnectivityResponse>(),
            UpdateConnectivityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Monitoring
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateMonitoringResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateMonitoringError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the monitoring settings for the cluster. You can use this operation to specify which Apache Kafka metrics you want Amazon MSK to send to Amazon CloudWatch. You can also specify settings for open monitoring with Prometheus.
    /// </remarks>
    public Task<UpdateMonitoringResponse> UpdateMonitoring(UpdateMonitoringRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/monitoring"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateMonitoringResponse>(),
            UpdateMonitoringError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Security
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateSecurityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateSecurityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the security settings for the cluster. You can use this operation to specify encryption and authentication on existing clusters.
    /// </remarks>
    public Task<UpdateSecurityResponse> UpdateSecurity(UpdateSecurityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/security"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateSecurityResponse>(),
            UpdateSecurityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Storage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateStorageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateStorageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates cluster broker volume size (or) sets cluster storage mode to TIERED.
    /// </remarks>
    public Task<UpdateStorageResponse> UpdateStorage(UpdateStorageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clusters/{ClusterArn}/storage"),
            [new TemplateParam("ClusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateStorageResponse>(),
            UpdateStorageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
