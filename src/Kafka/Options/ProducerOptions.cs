namespace Kafka.Options;

public class ProducerOptions<TKey, TValue>
{
    public string TopicName { get; set; } = string.Empty;

    public string BootstrapServers { get; set; } = string.Empty;
}