namespace Core.Models.OrderHistoryItemPayloads;

public record StateChangedInProcessPayload(string ProcessingMessage) : OrderHistoryItemPayload;