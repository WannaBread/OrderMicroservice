namespace Core.Abstractions.Services;

public interface IProductService
{
    Task<long> CreateProductAsync(string name, decimal price);
}