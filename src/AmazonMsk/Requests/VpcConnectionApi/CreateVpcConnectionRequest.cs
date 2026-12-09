using AmazonMsk.Models;

namespace AmazonMsk.Requests.VpcConnectionApi;

/// <summary>
/// The inputs of the CreateVpcConnection operation.
/// </summary>
public sealed record CreateVpcConnectionRequest
{
    public V1VpcConnectionRequest? Body { get; init; }
}
