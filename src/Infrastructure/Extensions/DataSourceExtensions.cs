using Core.Models;
using Npgsql;
using Npgsql.NameTranslation;

namespace Infrastructure.Extensions;

public static class DataSourceExtensions
{
    public static NpgsqlDataSourceBuilder MapEnums(this NpgsqlDataSourceBuilder builder)
    {
        builder.MapEnum<OrderState>(pgName: "order_state");
        builder.MapEnum<OrderHistoryItemKind>(pgName: "order_history_item_kind", new NpgsqlSnakeCaseNameTranslator());
        return builder;
    }
}