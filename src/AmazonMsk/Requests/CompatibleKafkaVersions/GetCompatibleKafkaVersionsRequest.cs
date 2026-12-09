namespace AmazonMsk.Requests.CompatibleKafkaVersions;

/// <summary>
/// The inputs of the GetCompatibleKafkaVersions operation.
/// </summary>
public sealed record GetCompatibleKafkaVersionsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster check.
    /// </summary>
    public string? ClusterArn { get; init; }
}
