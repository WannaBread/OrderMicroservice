namespace Gateway.Models;

public record OrderHistoryResponse(IEnumerable<OrderHistoryItemDto> OrderHistories);