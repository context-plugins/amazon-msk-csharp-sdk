namespace AmazonMsk.Requests.VpcConnectionApi;

/// <summary>
/// The inputs of the DescribeVpcConnection operation.
/// </summary>
public sealed record DescribeVpcConnectionRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies a MSK VPC connection.
    /// </summary>
    public required string Arn { get; init; }
}
