using Core.Abstractions.Repositories;
using Core.Models;
using Core.Models.Filters;
using Infrastructure.Extensions;
using Npgsql;

namespace Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public OrderRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<long> AddOrder(Order order)
    {
        const string sql = @"
            INSERT INTO orders (order_state, order_created_at, order_created_by) 
            VALUES (@state, @created_at,  @created_by)
            RETURNING order_id";

        await using NpgsqlCommand cmd = _dataSource.CreateCommand(sql);

        cmd.AddParameter("@state", order.State)
            .AddParameter("@created_at", order.OrderCreatedAt)
            .AddParameter("@created_by", order.OrderCreatedBy);

        object? result = await cmd.ExecuteScalarAsync();

        return Convert.ToInt64(result);
    }

    public async Task<Order> FindOrderById(long orderId)
    {
        const string sql = @"
            SELECT order_id, order_state, order_created_at, order_created_by 
            FROM orders
            WHERE order_id = @order_id;";
        await using NpgsqlCommand cmd = _dataSource.CreateCommand(sql).AddParameter("order_id", orderId);
        await using NpgsqlDataReader reader = await cmd.ExecuteReaderAsync();
        await reader.ReadAsync();
        return new Order(
            Id: reader.GetInt64(0),
            State: reader.GetFieldValue<OrderState>(1),
            OrderCreatedAt: reader.GetDateTime(2),
            OrderCreatedBy: reader.GetString(3));
    }

    public async Task ChangeOrderStatus(long id, OrderState orderState)
    {
        const string sql = @"
            UPDATE orders
            SET order_state = @state
            WHERE order_id = @id";

        await using NpgsqlCommand cmd = _dataSource.CreateCommand(sql);

        cmd.AddParameter("@state", orderState)
            .AddParameter("@id", id);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<PagedResult<Order>> SearchOrderAsync(OrderFilter filter, PageRequest pageRequest)
    {
        string sql = """
                     SELECT order_id, order_state, order_created_at, order_created_by 
                     FROM orders
                     WHERE (@ids IS NULL OR order_id = ANY(@ids))
                       AND (@orderState IS NULL OR order_state = @orderState)
                       AND (@orderCreator IS NULL OR order_created_by LIKE @orderCreator)
                     ORDER BY order_id
                     LIMIT @pageSize OFFSET @offset
                     """;

        string countSql = """
                          SELECT COUNT(*) 
                          FROM orders
                          WHERE (@ids IS NULL OR order_id = ANY(@ids))
                            AND (@orderState IS NULL OR order_state = @orderState)
                            AND (@orderCreator IS NULL OR order_created_by LIKE @orderCreator)
                          """;

        int totalCount;
        await using (NpgsqlCommand countCmd = _dataSource.CreateCommand(countSql))
        {
            countCmd.AddParameter("@ids", filter.Ids?.ToArray())
                .AddParameter("@orderState", filter.OrderState)
                .AddParameter("@orderCreator", filter.OrderCreator);

            object? countResult = await countCmd.ExecuteScalarAsync();
            totalCount = Convert.ToInt32(countResult);
        }

        var orders = new List<Order>();
        await using (NpgsqlCommand cmd = _dataSource.CreateCommand(sql))
        {
            cmd.AddParameter("@pageSize", pageRequest.PageSize)
                .AddParameter("@offset", (pageRequest.PageNumber - 1) * pageRequest.PageSize)
                .AddParameter("@ids", filter.Ids?.ToArray())
                .AddParameter("@orderState", filter.OrderState)
                .AddParameter("@orderCreator", filter.OrderCreator);

            await using NpgsqlDataReader reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                orders.Add(new Order(
                    Id: reader.GetInt64(0),
                    State: reader.GetFieldValue<OrderState>(1),
                    OrderCreatedAt: reader.GetDateTime(2),
                    OrderCreatedBy: reader.GetString(3)));
            }
        }

        return new PagedResult<Order>(
            orders,
            pageRequest.PageNumber,
            pageRequest.PageSize,
            totalCount);
    }
}