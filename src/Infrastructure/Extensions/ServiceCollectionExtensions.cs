using Core.Abstractions.Repositories;
using FluentMigrator.Runner;
using Infrastructure.Migrations;
using Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMigrations(this IServiceCollection services, IConfiguration configuration)
    {
        return services
            .AddFluentMigratorCore()
            .ConfigureRunner(runner =>
                runner
                    .AddPostgres()
                    .WithGlobalConnectionString(configuration
                        .GetConnectionString("main_data"))
                    .WithMigrationsIn(typeof(IMigrationAssemblyMarker).Assembly));
    }

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        return services
            .AddSingleton<IOrderRepository, OrderRepository>()
            .AddSingleton<IProductRepository, ProductRepository>()
            .AddSingleton<IOrderItemRepository, OrderItemRepository>()
            .AddSingleton<IOrderHistoryRepository, OrderHistoryRepository>();
    }

    public static IServiceCollection AddDataSource(this IServiceCollection services, IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("main_data");

        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.MapEnums();

        NpgsqlDataSource dataSource = dataSourceBuilder.Build();
        services.AddSingleton(dataSource);

        return services;
    }
}