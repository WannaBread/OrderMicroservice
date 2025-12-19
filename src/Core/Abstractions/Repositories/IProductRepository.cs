using Core.Models;
using Core.Models.Filters;

namespace Core.Abstractions.Repositories;

public interface IProductRepository
{
    Task<long> AddProduct(Product product);

    Task<PagedResult<Product>> SearchProductAsync(ProductFilter filter, PageRequest pageRequest);
}