namespace AmazonMsk.Requests.Replication;

/// <summary>
/// The inputs of the DeleteReplicator operation.
/// </summary>
public sealed record DeleteReplicatorRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the replicator to be deleted.
    /// </summary>
    public required string ReplicatorArn { get; init; }

    /// <summary>
    /// The current version of the replicator.
    /// </summary>
    public string? CurrentVersion { get; init; }
}
