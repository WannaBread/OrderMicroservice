namespace Core.Models.OrderHistoryItemPayloads;

public record OrderCreatedPayload(DateTime CreatedAt, string CreatedBy) : OrderHistoryItemPayload;
