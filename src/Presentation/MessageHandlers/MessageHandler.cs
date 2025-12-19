using Confluent.Kafka;
using Core.Abstractions.Services;
using KafkaCore.Abstractions;
using Orders.Kafka.Contracts;

namespace Presentation.MessageHandlers;

public class MessageHandler : IMessageHandler<OrderProcessingKey, OrderProcessingValue>
{
    private readonly IOrderService _orderService;

    public MessageHandler(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task HandleAsync(IEnumerable<Message<OrderProcessingKey, OrderProcessingValue>> kafkaMessages)
    {
        foreach (Message<OrderProcessingKey, OrderProcessingValue> kafkaMessage in kafkaMessages)
        {
            switch (kafkaMessage.Value.EventCase)
            {
                case OrderProcessingValue.EventOneofCase.ApprovalReceived:

                    await _orderService.ProcessOrder(kafkaMessage.Value.ApprovalReceived.OrderId, "Approval Received");

                    if (kafkaMessage.Value.ApprovalReceived.IsApproved is false)
                    {
                        await _orderService.ForceCancelOrder(kafkaMessage.Value.ApprovalReceived.OrderId);
                    }

                    break;

                case OrderProcessingValue.EventOneofCase.PackingStarted:

                    await _orderService.ProcessOrder(kafkaMessage.Value.PackingStarted.OrderId, "Packing Started");

                    break;

                case OrderProcessingValue.EventOneofCase.PackingFinished:

                    await _orderService.ProcessOrder(kafkaMessage.Value.PackingFinished.OrderId, "Packing Finished");

                    if (kafkaMessage.Value.PackingFinished.IsFinishedSuccessfully is false)
                    {
                        await _orderService.ForceCancelOrder(kafkaMessage.Value.PackingFinished.OrderId);
                    }

                    break;

                case OrderProcessingValue.EventOneofCase.DeliveryStarted:

                    await _orderService.ProcessOrder(kafkaMessage.Value.DeliveryStarted.OrderId, "Delivery Started");

                    break;

                case OrderProcessingValue.EventOneofCase.DeliveryFinished:

                    await _orderService.ProcessOrder(kafkaMessage.Value.DeliveryFinished.OrderId, "Delivery Finished");

                    if (kafkaMessage.Value.DeliveryFinished.IsFinishedSuccessfully is false)
                    {
                        await _orderService.ForceCancelOrder(kafkaMessage.Value.DeliveryFinished.OrderId);
                    }
                    else
                    {
                        await _orderService.CompleteOrder(kafkaMessage.Value.DeliveryFinished.OrderId);
                    }

                    break;
            }
        }
    }
}