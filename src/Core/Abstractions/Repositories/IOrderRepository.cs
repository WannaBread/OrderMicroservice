using Core.Models;
using Core.Models.Filters;

namespace Core.Abstractions.Repositories;

public interface IOrderRepository
{
    Task<long> AddOrder(Order order);

    Task<Order> FindOrderById(long orderId);

    Task ChangeOrderStatus(long id, OrderState orderState);

    Task<PagedResult<Order>> SearchOrderAsync(OrderFilter filter, PageRequest pageRequest);
}