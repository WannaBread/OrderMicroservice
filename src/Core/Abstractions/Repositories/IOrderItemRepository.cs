using Core.Models;
using Core.Models.Filters;

namespace Core.Abstractions.Repositories;

public interface IOrderItemRepository
{
    Task<long> AddOrderItem(OrderItem item);

    Task DeleteOrderItem(long orderId, long productId);

    Task<PagedResult<OrderItem>> SearchOrderAsync(OrderItemFilter filter, PageRequest pageRequest);
}