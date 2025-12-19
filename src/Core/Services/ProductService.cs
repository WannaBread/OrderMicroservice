using Core.Abstractions.Repositories;
using Core.Abstractions.Services;
using Core.Models;

namespace Core.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(
        IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<long> CreateProductAsync(string name, decimal price)
    {
        return await _productRepository.AddProduct(new Product(0, name, price));
    }
}