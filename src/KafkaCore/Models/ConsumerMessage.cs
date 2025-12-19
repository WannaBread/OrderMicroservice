using Confluent.Kafka;

namespace KafkaCore.Models;

public record ConsumerMessage<TKey, TValue>
{
    private readonly IConsumer<TKey, TValue> _consumer;
    private readonly ConsumeResult<TKey, TValue> _result;

    public ConsumerMessage(
        IConsumer<TKey, TValue> consumer,
        ConsumeResult<TKey, TValue> result)
    {
        _consumer = consumer;
        _result = result;
    }

    public Message<TKey, TValue> GetMessage()
    {
        return _result.Message;
    }

    public void Commit()
    {
        _consumer.Commit(_result);
    }
}