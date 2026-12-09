using AmazonMsk.Core;
using AmazonMsk.Core.Authentication;
using AmazonMsk.Core.Authentication.ApiKey;

namespace AmazonMsk;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonMskClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_MSK_SIGV4"));
    }
}
