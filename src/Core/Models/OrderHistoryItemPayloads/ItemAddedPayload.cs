namespace Core.Models.OrderHistoryItemPayloads;

public record ItemAddedPayload(long ProductId, int Quantity) : OrderHistoryItemPayload;
