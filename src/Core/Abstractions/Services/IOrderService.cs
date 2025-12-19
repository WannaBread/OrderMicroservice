using Core.Models;

namespace Core.Abstractions.Services;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(string userName);

    Task AddProductToOrderAsync(long orderId, long productId, int quantity);

    Task DeleteProductFromOrderAsync(long orderId, long productId);

    Task ProcessOrder(long orderId, string processMessage);

    Task CompleteOrder(long orderId);

    Task CancelOrder(long orderId);

    Task ForceCancelOrder(long orderId);

    Task<PagedResult<OrderHistoryItem>> GetOrderHistoryAsync(long orderId, int pageNumber, int pageSize);
}