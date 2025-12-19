using Confluent.Kafka;
using Kafka.Options;
using KafkaCore.Abstractions;
using KafkaCore.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using System.Threading.Channels;

namespace Kafka.Consumer;

public class KafkaConsumerBackgroundService<TKey, TValue> : BackgroundService
{
    private readonly IDeserializer<TKey> _keyDeserializer;
    private readonly IDeserializer<TValue> _valueDeserializer;
    private readonly ConsumerOptions<TKey, TValue> _consumerOptions;
    private readonly ConsumerHandlerOptions _consumerHandlerOptions;
    private readonly IMessageHandler<TKey, TValue> _messageHandler;

    public KafkaConsumerBackgroundService(
        IOptions<ConsumerOptions<TKey, TValue>> kafkaConsumerConfigOptions,
        IOptions<ConsumerHandlerOptions> consumerHandlerOptions,
        IDeserializer<TKey> keyDeserializer,
        IDeserializer<TValue> valueDeserializer,
        IMessageHandler<TKey, TValue> messageHandler)
    {
        _keyDeserializer = keyDeserializer;
        _valueDeserializer = valueDeserializer;
        _messageHandler = messageHandler;
        _consumerHandlerOptions = consumerHandlerOptions.Value;
        _consumerOptions = kafkaConsumerConfigOptions.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var kafkaConsumerReader = new KafkaConsumerReader<TKey, TValue>(
            _consumerOptions,
            _keyDeserializer,
            _valueDeserializer);

        var kafkaConsumerHandler = new KafkaConsumerHandler<TKey, TValue>(
            _consumerHandlerOptions,
            _messageHandler);

        var channelOptions = new BoundedChannelOptions(_consumerHandlerOptions.BatchSize)
        {
            SingleReader = true,
            SingleWriter = true,
        };

        var channel = Channel.CreateBounded<ConsumerMessage<TKey, TValue>>(channelOptions);
        await Task.WhenAll(
            kafkaConsumerReader.ReadAsync(channel.Writer),
            kafkaConsumerHandler.HandleAsync(channel.Reader));
    }
}