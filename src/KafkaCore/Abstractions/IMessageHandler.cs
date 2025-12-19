using Confluent.Kafka;

namespace KafkaCore.Abstractions;

public interface IMessageHandler<TKey, TValue>
{
    Task HandleAsync(IEnumerable<Message<TKey, TValue>> kafkaMessages);
}