using Core.Models;

namespace Core.Abstractions.Kafka;

public interface IOrderEventPublisher
{
    Task PublishOrderCreatedAsync(Order order);
}