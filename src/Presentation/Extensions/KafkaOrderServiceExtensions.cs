using Confluent.Kafka;
using Core.Abstractions.Kafka;
using Kafka.Consumer;
using Kafka.Producer;
using Kafka.Serializers;
using KafkaCore.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Orders.Kafka.Contracts;
using Presentation.MessageHandlers;
using Presentation.Publishers;

namespace Presentation.Extensions;

public static class KafkaOrderServiceExtensions
{
    public static void AddOrderServiceKafka(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddSingleton<IMessageHandler<OrderProcessingKey, OrderProcessingValue>, MessageHandler>();
        serviceCollection
            .AddSingleton<IKafkaProducer<OrderCreationKey, OrderCreationValue>,
                KafkaProducer<OrderCreationKey, OrderCreationValue>>();

        serviceCollection.AddSingleton<IOrderEventPublisher, KafkaOrderEventPublisher>();
        serviceCollection.AddSingleton<IDeserializer<OrderProcessingKey>, ProtoDeserializer<OrderProcessingKey>>();
        serviceCollection.AddSingleton<IDeserializer<OrderProcessingValue>, ProtoDeserializer<OrderProcessingValue>>();
        serviceCollection.AddSingleton<ISerializer<OrderCreationKey>, ProtoSerializer<OrderCreationKey>>();
        serviceCollection.AddSingleton<ISerializer<OrderCreationValue>, ProtoSerializer<OrderCreationValue>>();
        serviceCollection.AddHostedService<KafkaConsumerBackgroundService<OrderProcessingKey, OrderProcessingValue>>();
    }
}