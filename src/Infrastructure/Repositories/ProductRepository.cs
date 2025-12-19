using Core.Abstractions.Repositories;
using Core.Models;
using Core.Models.Filters;
using Infrastructure.Extensions;
using Npgsql;

namespace Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public ProductRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<long> AddProduct(Product product)
    {
        const string sql = @"
            INSERT INTO products (product_name, product_price) 
            VALUES (@name, @price)
            RETURNING product_id";

        await using NpgsqlCommand cmd = _dataSource.CreateCommand(sql);

        cmd.AddParameter("@name", product.Name)
            .AddParameter("@price", product.Price);

        object? result = await cmd.ExecuteScalarAsync();

        return Convert.ToInt64(result);
    }

    public async Task<PagedResult<Product>> SearchProductAsync(ProductFilter filter, PageRequest pageRequest)
    {
        string sql = """
                     SELECT product_id, product_name, product_price 
                     FROM products
                     WHERE (@ids IS NULL OR product_id = ANY(@ids))
                       AND (@minPrice IS NULL OR product_price >= @minPrice::numeric::money)
                       AND (@maxPrice IS NULL OR product_price <= @maxPrice::numeric::money)
                       AND (@nameSubstring IS NULL OR product_name ILIKE @nameSubstring)
                     ORDER BY product_id
                     LIMIT @pageSize OFFSET @offset
                     """;

        string countSql = """
                          SELECT COUNT(*) 
                          FROM products
                          WHERE (@ids IS NULL OR product_id = ANY(@ids))
                            AND (@minPrice IS NULL OR product_price >= @minPrice::numeric::money)
                            AND (@maxPrice IS NULL OR product_price <= @maxPrice::numeric::money)
                            AND (@nameSubstring IS NULL OR product_name ILIKE @nameSubstring)
                          """;

        int totalCount;
        await using (NpgsqlCommand countCmd = _dataSource.CreateCommand(countSql))
        {
            countCmd.AddParameter("@ids", filter.Ids?.ToArray())
                .AddParameter("@minPrice", filter.MinPrice)
                .AddParameter("@maxPrice", filter.MaxPrice)
                .AddParameter("@nameSubstring", $"%{filter.NameSubstring}%");

            object? countResult = await countCmd.ExecuteScalarAsync();
            totalCount = Convert.ToInt32(countResult);
        }

        var products = new List<Product>();
        await using (NpgsqlCommand cmd = _dataSource.CreateCommand(sql))
        {
            cmd.AddParameter("@pageSize", pageRequest.PageSize)
                .AddParameter("@offset", (pageRequest.PageNumber - 1) * pageRequest.PageSize)
                .AddParameter("@ids", filter.Ids?.ToArray())
                .AddParameter("@minPrice", filter.MinPrice)
                .AddParameter("@maxPrice", filter.MaxPrice)
                .AddParameter("@nameSubstring", $"%{filter.NameSubstring}%");

            await using NpgsqlDataReader reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                products.Add(new Product(
                    Id: reader.GetInt64(0),
                    Name: reader.GetString(1),
                    Price: reader.GetDecimal(2)));
            }
        }

        return new PagedResult<Product>(
            products,
            pageRequest.PageNumber,
            pageRequest.PageSize,
            totalCount);
    }
}