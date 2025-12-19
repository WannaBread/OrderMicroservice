using Confluent.Kafka;
using Kafka.Options;
using KafkaCore.Abstractions;
using KafkaCore.Models;
using Microsoft.Extensions.Options;

namespace Kafka.Producer;

public class KafkaProducer<TKey, TValue> : IKafkaProducer<TKey, TValue>, IDisposable
{
    private readonly IProducer<TKey, TValue> _producer;
    private readonly string _topicName;

    public KafkaProducer(
        IOptions<ProducerOptions<TKey, TValue>> producerOptions,
        ISerializer<TKey> keySerializer,
        ISerializer<TValue> valueSerializer)
    {
        _topicName = producerOptions.Value.TopicName;

        var config = new ProducerConfig
        {
            BootstrapServers = producerOptions.Value.BootstrapServers,
        };

        _producer = new ProducerBuilder<TKey, TValue>(config)
            .SetKeySerializer(keySerializer)
            .SetValueSerializer(valueSerializer)
            .Build();
    }

    public async Task ProduceAsync(ProducerMessage<TKey, TValue> message)
    {
        var msg = new Message<TKey, TValue>
        {
            Key = message.Key,
            Value = message.Value,
        };

        await _producer.ProduceAsync(
            _topicName,
            msg);
    }

    public void Dispose()
    {
        _producer.Dispose();
    }
}