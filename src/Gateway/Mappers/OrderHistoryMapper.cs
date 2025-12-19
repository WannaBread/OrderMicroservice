using Gateway.Models;
using Gateway.Models.Payloads;
using Presentation.Grpc;
using OrderHistoryItemKind = Gateway.Models.OrderHistoryItemKind;
using OrderState = Gateway.Models.OrderState;

namespace Gateway.Mappers;

public static class OrderHistoryMapper
{
    public static OrderHistoryResponse ToDomain(this GetOrderHistoryReply reply)
    {
        ArgumentNullException.ThrowIfNull(reply);
        IEnumerable<OrderHistoryItemDto> histories = reply.Items.Select(item => item.ToDomain());

        return new OrderHistoryResponse(histories);
    }

    public static OrderHistoryItemDto ToDomain(this OrderHistoryItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        return new OrderHistoryItemDto(
            Id: item.OrderHistoryItemId,
            OrderId: item.OrderId,
            OrderHistoryItemCreatedAt: item.OrderHistoryItemCreatedAt.ToDateTime(),
            OrderHistoryItemKind: item.OrderHistoryItemKind.ToDomain(),
            OrderHistoryItemPayload: item.MapPayload());
    }

    public static OrderHistoryItemKind ToDomain(this Presentation.Grpc.OrderHistoryItemKind kind)
    {
        return kind switch
        {
            Presentation.Grpc.OrderHistoryItemKind.Created => OrderHistoryItemKind.Created,
            Presentation.Grpc.OrderHistoryItemKind.ItemAdded => OrderHistoryItemKind.ItemAdded,
            Presentation.Grpc.OrderHistoryItemKind.ItemRemoved => OrderHistoryItemKind.ItemRemoved,
            Presentation.Grpc.OrderHistoryItemKind.StateChanged => OrderHistoryItemKind.StateChanged,
            Presentation.Grpc.OrderHistoryItemKind.StateChangedInProcess => OrderHistoryItemKind.StateChangedInProcess,
            Presentation.Grpc.OrderHistoryItemKind.Unspecified => throw new ArgumentOutOfRangeException(
                nameof(kind),
                kind,
                null),

            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
        };
    }

    public static OrderState ToDomain(this Presentation.Grpc.OrderState state)
    {
        return state switch
        {
            Presentation.Grpc.OrderState.Created => OrderState.Created,
            Presentation.Grpc.OrderState.Processing => OrderState.Processing,
            Presentation.Grpc.OrderState.Completed => OrderState.Completed,
            Presentation.Grpc.OrderState.Cancelled => OrderState.Cancelled,
            Presentation.Grpc.OrderState.Unspecified => throw new ArgumentOutOfRangeException(
                nameof(state),
                state,
                null),
            _ => throw new ArgumentOutOfRangeException(nameof(state), state, null),
        };
    }

    private static Payload? MapPayload(this OrderHistoryItem item)
    {
        return item.OrderHistoryItemPayloadCase switch
        {
            OrderHistoryItem.OrderHistoryItemPayloadOneofCase.CreatedPayload => new CreatePayload(),
            OrderHistoryItem.OrderHistoryItemPayloadOneofCase.ItemAddedPayload =>
                new ItemAddPayload(item.ItemAddedPayload.ProductId, item.ItemAddedPayload.Quantity),

            OrderHistoryItem.OrderHistoryItemPayloadOneofCase.ItemRemovedPayload =>
                new ItemRemovePayload(item.ItemRemovedPayload.ProductId),

            OrderHistoryItem.OrderHistoryItemPayloadOneofCase.StateChangedPayload =>
                new ChangeStatePayload(
                    PreviousState: item.StateChangedPayload.OldState.ToDomain(),
                    NewState: item.StateChangedPayload.NewState.ToDomain()),

            OrderHistoryItem.OrderHistoryItemPayloadOneofCase.StateChangedInProcessPayload =>
                new ChangeStateInProcessPayload(
                    ProcessMessage: item.StateChangedInProcessPayload.ProcessMessage),

            OrderHistoryItem.OrderHistoryItemPayloadOneofCase.None => null,
            _ => throw new ArgumentOutOfRangeException(nameof(item), item, null),
        };
    }
}