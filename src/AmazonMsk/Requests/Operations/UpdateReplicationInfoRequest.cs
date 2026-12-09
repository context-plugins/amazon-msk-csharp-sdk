using AmazonMsk.Models;

namespace AmazonMsk.Requests.Operations;

/// <summary>
/// The inputs of the UpdateReplicationInfo operation.
/// </summary>
public sealed record UpdateReplicationInfoRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the replicator to be updated.
    /// </summary>
    public required string ReplicatorArn { get; init; }

    public ReplicationV1ReplicatorsReplicationInfoRequest? Body { get; init; }
}
