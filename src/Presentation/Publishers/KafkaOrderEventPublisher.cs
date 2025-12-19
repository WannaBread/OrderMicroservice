using Core.Abstractions.Kafka;
using Core.Models;
using Google.Protobuf.WellKnownTypes;
using KafkaCore.Abstractions;
using KafkaCore.Models;
using Orders.Kafka.Contracts;

namespace Presentation.Publishers;

public class KafkaOrderEventPublisher : IOrderEventPublisher
{
    private readonly IKafkaProducer<OrderCreationKey, OrderCreationValue> _producer;

    public KafkaOrderEventPublisher(IKafkaProducer<OrderCreationKey, OrderCreationValue> producer)
    {
        _producer = producer;
    }

    public async Task PublishOrderCreatedAsync(Order order)
    {
        await _producer.ProduceAsync(
            new ProducerMessage<OrderCreationKey, OrderCreationValue>(
                new OrderCreationKey
                {
                    OrderId = order.Id,
                },
                new OrderCreationValue
                {
                    OrderCreated = new OrderCreationValue.Types.OrderCreated
                    {
                        CreatedAt = order.OrderCreatedAt.ToTimestamp(),
                        OrderId = order.Id,
                    },
                }));
    }
}