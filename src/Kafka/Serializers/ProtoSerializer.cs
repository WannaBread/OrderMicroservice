using Confluent.Kafka;
using Google.Protobuf;

namespace Kafka.Serializers;

public class ProtoSerializer<T> : ISerializer<T> where T : IMessage<T>
{
    public byte[] Serialize(T data, SerializationContext context)
    {
        return data.ToByteArray();
    }
}