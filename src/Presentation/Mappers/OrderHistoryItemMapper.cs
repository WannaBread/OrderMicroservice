using Google.Protobuf.WellKnownTypes;

namespace Presentation.Mappers;

public static class OrderHistoryItemMapper
{
    public static Grpc.OrderHistoryItem ToProto(Core.Models.OrderHistoryItem domainModel)
    {
        ArgumentNullException.ThrowIfNull(domainModel);

        var protoMessage = new Grpc.OrderHistoryItem
        {
            OrderHistoryItemId = domainModel.OrderHistoryItemId,
            OrderId = domainModel.OrderId,
            OrderHistoryItemCreatedAt = Timestamp.FromDateTime(domainModel.OrderHistoryItemCreatedAt.ToUniversalTime()),
            OrderHistoryItemKind = ToProtoKind(domainModel.OrderHistoryItemKind),
        };

        if (domainModel.OrderHistoryItemPayload != null)
        {
            MapPayloadToProto(domainModel.OrderHistoryItemPayload, protoMessage);
        }

        return protoMessage;
    }

    private static Grpc.OrderHistoryItemKind ToProtoKind(Core.Models.OrderHistoryItemKind domainKind) =>
        domainKind switch
        {
            Core.Models.OrderHistoryItemKind.Created => Grpc.OrderHistoryItemKind.Created,
            Core.Models.OrderHistoryItemKind.ItemAdded => Grpc.OrderHistoryItemKind.ItemAdded,
            Core.Models.OrderHistoryItemKind.ItemRemoved => Grpc.OrderHistoryItemKind.ItemRemoved,
            Core.Models.OrderHistoryItemKind.StateChanged => Grpc.OrderHistoryItemKind.StateChanged,
            Core.Models.OrderHistoryItemKind.StateChangedInProcess => Grpc.OrderHistoryItemKind.StateChangedInProcess,
            _ => Grpc.OrderHistoryItemKind.Unspecified,
        };

    private static void MapPayloadToProto(
        Core.Models.OrderHistoryItemPayloads.OrderHistoryItemPayload payload,
        Grpc.OrderHistoryItem protoMessage)
    {
        switch (payload)
        {
            case Core.Models.OrderHistoryItemPayloads.OrderCreatedPayload orderCreated:
                protoMessage.CreatedPayload = new Grpc.OrderCreatedPayload
                {
                    CreatedAt = Timestamp.FromDateTime(orderCreated.CreatedAt.ToUniversalTime()),
                    CreatedBy = orderCreated.CreatedBy,
                };
                break;

            case Core.Models.OrderHistoryItemPayloads.ItemAddedPayload itemAdded:
                protoMessage.ItemAddedPayload = new Grpc.ItemAddedPayload
                {
                    ProductId = itemAdded.ProductId,
                    Quantity = itemAdded.Quantity,
                };
                break;

            case Core.Models.OrderHistoryItemPayloads.ItemRemovedPayload itemRemoved:
                protoMessage.ItemRemovedPayload = new Grpc.ItemRemovedPayload
                {
                    ProductId = itemRemoved.ProductId,
                };
                break;

            case Core.Models.OrderHistoryItemPayloads.StateChangedPayload stateChanged:
                protoMessage.StateChangedPayload = new Grpc.StateChangedPayload
                {
                    OldState = ToProtoOrderState(stateChanged.OldState),
                    NewState = ToProtoOrderState(stateChanged.NewState),
                };
                break;
            case Core.Models.OrderHistoryItemPayloads.StateChangedInProcessPayload stateChangedInProcess:
                protoMessage.StateChangedInProcessPayload = new Grpc.StateChangedInProcessPayload
                {
                    ProcessMessage = stateChangedInProcess.ProcessingMessage,
                };
                break;

            default:
                throw new ArgumentException($"Неизвестный тип payload: {payload.GetType().Name}", nameof(payload));
        }
    }

    private static Grpc.OrderState ToProtoOrderState(Core.Models.OrderState domainState) =>
        domainState switch
        {
            Core.Models.OrderState.Created => Grpc.OrderState.Created,
            Core.Models.OrderState.Processing => Grpc.OrderState.Processing,
            Core.Models.OrderState.Completed => Grpc.OrderState.Completed,
            Core.Models.OrderState.Cancelled => Grpc.OrderState.Cancelled,
            _ => Grpc.OrderState.Unspecified,
        };
}