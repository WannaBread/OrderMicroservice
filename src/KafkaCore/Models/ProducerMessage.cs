namespace KafkaCore.Models;

public record ProducerMessage<TKey, TValue>(TKey Key, TValue Value);