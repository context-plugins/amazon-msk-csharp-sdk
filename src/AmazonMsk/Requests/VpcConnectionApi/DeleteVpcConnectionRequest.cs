namespace AmazonMsk.Requests.VpcConnectionApi;

/// <summary>
/// The inputs of the DeleteVpcConnection operation.
/// </summary>
public sealed record DeleteVpcConnectionRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies an MSK VPC connection.
    /// </summary>
    public required string Arn { get; init; }
}
