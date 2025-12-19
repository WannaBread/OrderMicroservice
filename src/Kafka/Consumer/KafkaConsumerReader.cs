using Confluent.Kafka;
using Kafka.Options;
using KafkaCore.Abstractions;
using KafkaCore.Models;
using System.Threading.Channels;

namespace Kafka.Consumer;

public class KafkaConsumerReader<TKey, TValue> : IKafkaConsumerReader<TKey, TValue>
{
    private readonly IDeserializer<TKey> _keyDeserializer;
    private readonly IDeserializer<TValue> _valueDeserializer;
    private readonly ConsumerOptions<TKey, TValue> _options;

    public KafkaConsumerReader(ConsumerOptions<TKey, TValue> options, IDeserializer<TKey> keyDeserializer, IDeserializer<TValue> valueDeserializer)
    {
        _keyDeserializer = keyDeserializer;
        _valueDeserializer = valueDeserializer;
        _options = options;
    }

    public async Task ReadAsync(ChannelWriter<ConsumerMessage<TKey, TValue>> writer)
    {
        var consumerConfiguration = new ConsumerConfig
        {
            BootstrapServers = _options.BootstrapServers,
            GroupId = _options.GroupId,
        };

        using IConsumer<TKey, TValue> consumer = new ConsumerBuilder<TKey, TValue>(consumerConfiguration)
            .SetKeyDeserializer(_keyDeserializer)
            .SetValueDeserializer(_valueDeserializer)
            .Build();

        consumer.Subscribe(_options.Topics);

        try
        {
            ConsumeResult<TKey, TValue>? res = consumer.Consume();

            var msg = new ConsumerMessage<TKey, TValue>(
                consumer,
                res);

            await writer.WriteAsync(msg);
        }
        finally
        {
            consumer.Close();
        }
    }
}