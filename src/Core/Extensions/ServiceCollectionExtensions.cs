using Core.Abstractions.Services;
using Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        return services
            .AddSingleton<IOrderService, OrderService>()
            .AddSingleton<IProductService, ProductService>();
    }
}