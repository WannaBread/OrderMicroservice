namespace Core.Models.OrderHistoryItemPayloads;

public record StateChangedPayload(OrderState OldState, OrderState NewState) : OrderHistoryItemPayload;
