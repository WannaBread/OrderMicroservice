using System.Collections.ObjectModel;

namespace Kafka.Options;

public class ConsumerOptions<TKey, TValue>
{
    public string BootstrapServers { get; set; } = string.Empty;

    public Collection<string> Topics { get; } = new();

    public string GroupId { get; set; } = string.Empty;
}
