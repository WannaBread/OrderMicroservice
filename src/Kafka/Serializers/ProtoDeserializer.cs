using Confluent.Kafka;
using Google.Protobuf;

namespace Kafka.Serializers;

public class ProtoDeserializer<T> : IDeserializer<T> where T : IMessage<T>, new()
{
    private readonly MessageParser<T> _messageParser = new(() => new T());

    public T Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context)
    {
        if (isNull)
        {
            throw new ArgumentNullException(nameof(data), "Message can't be null");
        }

        return _messageParser.ParseFrom(data);
    }
}