using Core.Models.OrderHistoryItemPayloads;

namespace Core.Models;

public record OrderHistoryItem(long OrderHistoryItemId, long OrderId, DateTime OrderHistoryItemCreatedAt, OrderHistoryItemKind OrderHistoryItemKind, OrderHistoryItemPayload? OrderHistoryItemPayload);