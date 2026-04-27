using ChronosAtelier.Application.Abstractions.Services;
using ChronosAtelier.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ChronosAtelier.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IOrderService, OrderService>();
        return services;
    }
}
