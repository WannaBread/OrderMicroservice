using Core.Abstractions.Repositories;
using Core.Models;
using Core.Models.Filters;
using Core.Models.OrderHistoryItemPayloads;
using Infrastructure.Extensions;
using Npgsql;
using NpgsqlTypes;
using System.Text.Json;

namespace Infrastructure.Repositories;

public class OrderHistoryRepository : IOrderHistoryRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public OrderHistoryRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<long> AddOrderHistoryItem(OrderHistoryItem orderHistoryItem)
    {
        const string sql = @"
            INSERT INTO order_history (
                order_id,
                order_history_item_created_at,
                order_history_item_kind,
                order_history_item_payload
            ) VALUES (
                @orderId,
                @createdAt,
                @kind,
                @payload
            )
            RETURNING order_history_item_id";

        await using NpgsqlCommand cmd = _dataSource.CreateCommand(sql);

        cmd.AddParameter("@orderId", orderHistoryItem.OrderId)
            .AddParameter("@createdAt", orderHistoryItem.OrderHistoryItemCreatedAt)
            .AddParameter("@kind", orderHistoryItem.OrderHistoryItemKind);
        cmd.Parameters.AddWithValue("@payload", NpgsqlDbType.Jsonb, JsonSerializer.Serialize(orderHistoryItem.OrderHistoryItemPayload));

        object? result = await cmd.ExecuteScalarAsync();
        return Convert.ToInt64(result);
    }

    public async Task<PagedResult<OrderHistoryItem>> SearchOrderHistoryAsync(OrderHistoryFilter filter, PageRequest pageRequest)
    {
        string sql = """
                     SELECT order_history_item_id, order_id, order_history_item_created_at, order_history_item_kind, order_history_item_payload 
                     FROM order_history
                     WHERE (order_id is null or order_id = ANY(@orderIds))
                     And (order_history_item_kind is null or order_history_item_kind = @kind)
                     ORDER BY order_history_item_id
                     LIMIT @pageSize OFFSET @offset
                     """
            ;
        string countSql = """
                       SELECT COUNT(*) 
                       FROM order_history
                       WHERE (order_id is null or order_id = ANY(@orderIds))
                       And (order_history_item_kind is null or order_history_item_kind = @kind)
                       """;

        int totalCount;
        await using (NpgsqlCommand countCmd = _dataSource.CreateCommand(countSql))
        {
            countCmd.AddParameter("@orderIds", filter.OrderIds);
            countCmd.AddParameter("@kind", filter.OrderHistoryItemKind);

            object? countResult = await countCmd.ExecuteScalarAsync();
            totalCount = Convert.ToInt32(countResult);
        }

        var items = new List<OrderHistoryItem>();
        await using (NpgsqlCommand cmd = _dataSource.CreateCommand(sql))
        {
            cmd.AddParameter("@pageSize", pageRequest.PageSize)
                .AddParameter("@offset", (pageRequest.PageNumber - 1) * pageRequest.PageSize)
                .AddParameter("@orderIds", filter.OrderIds)
                .AddParameter("@kind", filter.OrderHistoryItemKind);

            await using NpgsqlDataReader reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                items.Add(new OrderHistoryItem(
                    OrderHistoryItemId: reader.GetInt64(0),
                    OrderId: reader.GetInt64(1),
                    OrderHistoryItemCreatedAt: reader.GetDateTime(2),
                    OrderHistoryItemKind: reader.GetFieldValue<OrderHistoryItemKind>(3),
                    OrderHistoryItemPayload: JsonSerializer.Deserialize<OrderHistoryItemPayload>(reader.GetString(4))));
            }
        }

        return new PagedResult<OrderHistoryItem>(
            items,
            pageRequest.PageNumber,
            pageRequest.PageSize,
            totalCount);
    }
}