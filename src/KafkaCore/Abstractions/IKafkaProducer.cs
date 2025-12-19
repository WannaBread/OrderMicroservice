using KafkaCore.Models;

namespace KafkaCore.Abstractions;

public interface IKafkaProducer<TKey, TValue>
{
    Task ProduceAsync(ProducerMessage<TKey, TValue> message);
}