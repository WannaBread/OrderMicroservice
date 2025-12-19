using Confluent.Kafka;
using Kafka.Options;
using KafkaCore.Abstractions;
using KafkaCore.Models;
using System.Threading.Channels;

namespace Kafka.Consumer;

public class KafkaConsumerHandler<TKey, TValue>
{
    private readonly ConsumerHandlerOptions _consumerHandlerOptions;
    private readonly IMessageHandler<TKey, TValue> _handler;

    public KafkaConsumerHandler(
        ConsumerHandlerOptions options,
        IMessageHandler<TKey, TValue> handler)
    {
        _consumerHandlerOptions = options;
        _handler = handler;
    }

    public async Task HandleAsync(ChannelReader<ConsumerMessage<TKey, TValue>> reader)
    {
        IAsyncEnumerable<IReadOnlyList<ConsumerMessage<TKey, TValue>>> chunkedMessages =
            reader
                .ReadAllAsync()
                .ChunkAsync(_consumerHandlerOptions.BatchSize, TimeSpan.FromSeconds(_consumerHandlerOptions.Timeout));

        await foreach (IReadOnlyList<ConsumerMessage<TKey, TValue>> messages in chunkedMessages)
        {
            IEnumerable<Message<TKey, TValue>> chunk = messages.Select(message => message.GetMessage());
            await _handler.HandleAsync(chunk);
            foreach (ConsumerMessage<TKey, TValue> message in messages)
            {
                message.Commit();
            }
        }
    }
}