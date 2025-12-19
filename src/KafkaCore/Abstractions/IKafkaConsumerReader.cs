using KafkaCore.Models;
using System.Threading.Channels;

namespace KafkaCore.Abstractions;

public interface IKafkaConsumerReader<TKey, TValue>
{
    Task ReadAsync(ChannelWriter<ConsumerMessage<TKey, TValue>> writer);
}