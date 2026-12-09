using AmazonMsk.Servers;

namespace AmazonMsk;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultManagedStreamingForKafkaConnectorsApiOptions DefaultManagedStreamingForKafkaConnectorsApi { get; set; } = new();
}
