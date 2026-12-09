using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonMsk.Core.Exceptions;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Core.Authentication;

internal sealed class UnconfiguredAuthScheme(string name) : IAuthScheme
{
    public string Name { get; } = name;

    public ValueTask<AuthOutcome> Apply(HttpRequestMessage request, CancellationToken cancellationToken) =>
        throw AuthSchemeException.Unconfigured(CallContext.For(request), MissingSchemes.Of([[Name]]));
}
