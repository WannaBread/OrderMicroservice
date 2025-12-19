using Core.Models;
using Core.Models.Filters;

namespace Core.Abstractions.Repositories;

public interface IOrderHistoryRepository
{
    Task<long> AddOrderHistoryItem(OrderHistoryItem orderHistoryItem);

    Task<PagedResult<OrderHistoryItem>> SearchOrderHistoryAsync(OrderHistoryFilter filter, PageRequest pageRequest);
}