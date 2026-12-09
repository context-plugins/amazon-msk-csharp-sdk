using System.Text.Json.Serialization;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Models;

public record GetBootstrapBrokersResponse
{
    /// <summary>
    /// A string containing one or more hostname:port pairs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootstrapBrokerString")]
    public string? BootstrapBrokerString { get; init; }

    /// <summary>
    /// A string containing one or more DNS names (or IP) and TLS port pairs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootstrapBrokerStringTls")]
    public string? BootstrapBrokerStringTls { get; init; }

    /// <summary>
    /// A string containing one or more DNS names (or IP) and Sasl Scram port pairs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootstrapBrokerStringSaslScram")]
    public string? BootstrapBrokerStringSaslScram { get; init; }

    /// <summary>
    /// A string that contains one or more DNS names (or IP addresses) and SASL IAM port pairs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootstrapBrokerStringSaslIam")]
    public string? BootstrapBrokerStringSaslIam { get; init; }

    /// <summary>
    /// A string containing one or more DNS names (or IP) and TLS port pairs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootstrapBrokerStringPublicTls")]
    public string? BootstrapBrokerStringPublicTls { get; init; }

    /// <summary>
    /// A string containing one or more DNS names (or IP) and Sasl Scram port pairs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootstrapBrokerStringPublicSaslScram")]
    public string? BootstrapBrokerStringPublicSaslScram { get; init; }

    /// <summary>
    /// A string that contains one or more DNS names (or IP addresses) and SASL IAM port pairs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootstrapBrokerStringPublicSaslIam")]
    public string? BootstrapBrokerStringPublicSaslIam { get; init; }

    /// <summary>
    /// A string containing one or more DNS names (or IP) and TLS port pairs for VPC connectivity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootstrapBrokerStringVpcConnectivityTls")]
    public string? BootstrapBrokerStringVpcConnectivityTls { get; init; }

    /// <summary>
    /// A string containing one or more DNS names (or IP) and SASL/SCRAM port pairs for VPC connectivity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootstrapBrokerStringVpcConnectivitySaslScram")]
    public string? BootstrapBrokerStringVpcConnectivitySaslScram { get; init; }

    /// <summary>
    /// A string containing one or more DNS names (or IP) and SASL/IAM port pairs for VPC connectivity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootstrapBrokerStringVpcConnectivitySaslIam")]
    public string? BootstrapBrokerStringVpcConnectivitySaslIam { get; init; }

    /// <summary>
    /// A string that contains one or more DNS names (or IP) and port pairs for IPv6 connectivity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootstrapBrokerStringIpv6")]
    public string? BootstrapBrokerStringIpv6 { get; init; }

    /// <summary>
    /// A string that contains one or more DNS names (or IP) and TLS port pairs for IPv6 connectivity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootstrapBrokerStringTlsIpv6")]
    public string? BootstrapBrokerStringTlsIpv6 { get; init; }

    /// <summary>
    /// A string that contains one or more DNS names (or IP) and SASL SCRAM port pairs for IPv6 connectivity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootstrapBrokerStringSaslScramIpv6")]
    public string? BootstrapBrokerStringSaslScramIpv6 { get; init; }

    /// <summary>
    /// A string that contains one or more DNS names (or IP) and SASL IAM port pairs for IPv6 connectivity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootstrapBrokerStringSaslIamIpv6")]
    public string? BootstrapBrokerStringSaslIamIpv6 { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
