namespace Core.Models.OrderHistoryItemPayloads;

public record ItemRemovedPayload(long ProductId) : OrderHistoryItemPayload;
