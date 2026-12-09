using System.Net.Http;
using AmazonMsk.Api;
using AmazonMsk.Core;
using AmazonMsk.Core.Configuration;
using AmazonMsk.Core.Logging;
using AmazonMsk.Core.Models;

namespace AmazonMsk;

/// <summary>
/// Generated from AWS's published Smithy model for Managed Streaming for Kafka. 5 operation(s).
/// </summary>
public sealed class AmazonMskClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonMskClient(HttpClient httpClient, AmazonMskClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonMskClient/2018-11-14 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2018-11-14"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_MSK_LOG"),
            "AmazonMskClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Channels Channels => field ??= new Channels(_rawClient, _server, _auth);

    public Clusters Clusters => field ??= new Clusters(_rawClient, _server, _auth);

    public CompatibleKafkaVersions CompatibleKafkaVersions =>
        field ??= new CompatibleKafkaVersions(_rawClient, _server, _auth);

    public Configurations Configurations => field ??= new Configurations(_rawClient, _server, _auth);

    public Connectors Connectors => field ??= new Connectors(_rawClient, _server, _auth);

    public CustomPlugins CustomPlugins => field ??= new CustomPlugins(_rawClient, _server, _auth);

    public KafkaVersions KafkaVersions => field ??= new KafkaVersions(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Policy Policy => field ??= new Policy(_rawClient, _server, _auth);

    public Replication Replication => field ??= new Replication(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public Topics Topics => field ??= new Topics(_rawClient, _server, _auth);

    public VpcConnectionApi VpcConnectionApi => field ??= new VpcConnectionApi(_rawClient, _server, _auth);

    public WorkerConfigurations WorkerConfigurations => field ??= new WorkerConfigurations(_rawClient, _server, _auth);
}
