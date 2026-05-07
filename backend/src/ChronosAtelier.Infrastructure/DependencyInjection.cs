using ChronosAtelier.Application.Abstractions.Persistence;
using ChronosAtelier.Application.Abstractions.Services;
using ChronosAtelier.Infrastructure.Persistence;
using ChronosAtelier.Infrastructure.Persistence.Repositories;
using ChronosAtelier.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ChronosAtelier.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SqlServer")
            ?? throw new InvalidOperationException("Connection string 'SqlServer' was not configured.");

        services.AddDbContext<ChronosAtelierDbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions => sqlOptions.EnableRetryOnFailure(5)));

        services.AddScoped<IWatchRepository, WatchRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IImageRepository, ImageRepository>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();
        return services;
    }
}
