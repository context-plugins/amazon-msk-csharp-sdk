using AmazonMsk.Models;

namespace AmazonMsk.Requests.Replication;

/// <summary>
/// The inputs of the CreateReplicator operation.
/// </summary>
public sealed record CreateReplicatorRequest
{
    public ReplicationV1ReplicatorsRequest? Body { get; init; }
}
