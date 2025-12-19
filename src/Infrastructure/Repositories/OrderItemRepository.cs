using Core.Abstractions.Repositories;
using Core.Models;
using Core.Models.Filters;
using Infrastructure.Extensions;
using Npgsql;

namespace Infrastructure.Repositories;

public class OrderItemRepository : IOrderItemRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public OrderItemRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<long> AddOrderItem(OrderItem item)
    {
        const string sql = @"
        INSERT INTO order_items (order_id, product_id, order_item_quantity, order_item_deleted) 
        VALUES (@orderId, @productId, @quantity, @deleted)
        RETURNING order_item_id";

        await using NpgsqlCommand cmd = _dataSource.CreateCommand(sql);

        cmd.AddParameter("@orderId", item.OrderId)
            .AddParameter("@productId", item.ProductId)
            .AddParameter("@quantity", item.Quantity)
            .AddParameter("@deleted", item.Deleted);

        object? result = await cmd.ExecuteScalarAsync();
        return Convert.ToInt64(result);
    }

    public async Task DeleteOrderItem(long orderId, long productId)
    {
        const string sql = @"
        UPDATE order_items
        SET order_item_deleted = TRUE
        WHERE order_id = @orderId AND product_id = @productId";

        await using NpgsqlCommand cmd = _dataSource.CreateCommand(sql);
        cmd.AddParameter("@orderId", orderId)
            .AddParameter("@productId", productId);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<PagedResult<OrderItem>> SearchOrderAsync(OrderItemFilter filter, PageRequest pageRequest)
    {
        string sql = """
                     SELECT order_item_id, order_id, product_id, order_item_quantity, order_item_deleted 
                     FROM order_items
                     WHERE (@orderIds IS NULL OR order_id = ANY(@orderIds))
                        AND (@productIds IS NULL OR product_id = ANY(@productIds))
                        AND (@deleted IS NULL OR order_item_deleted = @deleted)
                     ORDER BY order_item_id
                     LIMIT @pageSize OFFSET @offset
                     """;

        string countSql = """
                          SELECT COUNT(*) 
                          FROM order_items
                          WHERE (@orderIds IS NULL OR order_id = ANY(@orderIds))
                            AND (@productIds IS NULL OR product_id = ANY(@productIds))
                            AND (@deleted IS NULL OR order_item_deleted = @deleted)
                          """;

        int totalCount;
        await using (NpgsqlCommand countCmd = _dataSource.CreateCommand(countSql))
        {
            countCmd.AddParameter("@orderIds", filter.OrderIds)
                .AddParameter("@productIds", filter.ProductIds)
                .AddParameter("@deleted", filter.IsDeleted);

            object? countResult = await countCmd.ExecuteScalarAsync();
            totalCount = Convert.ToInt32(countResult);
        }

        var items = new List<OrderItem>();
        await using (NpgsqlCommand cmd = _dataSource.CreateCommand(sql))
        {
            cmd.AddParameter("@pageSize", pageRequest.PageSize)
                .AddParameter("@offset", (pageRequest.PageNumber - 1) * pageRequest.PageSize)
                .AddParameter("@orderIds", filter.OrderIds)
                .AddParameter("@productIds", filter.ProductIds)
                .AddParameter("@deleted", filter.IsDeleted);

            await using NpgsqlDataReader reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                items.Add(new OrderItem(
                    Id: reader.GetInt64(0),
                    OrderId: reader.GetInt64(1),
                    ProductId: reader.GetInt64(2),
                    Quantity: reader.GetInt32(3),
                    Deleted: reader.GetBoolean(4)));
            }
        }

        return new PagedResult<OrderItem>(
            items,
            pageRequest.PageNumber,
            pageRequest.PageSize,
            totalCount);
    }
}