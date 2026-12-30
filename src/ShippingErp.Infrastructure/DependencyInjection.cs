using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ShippingErp.Application.Common.Abstractions;
using ShippingErp.Application.Shipments.Abstractions;
using ShippingErp.Infrastructure.Common;
using ShippingErp.Infrastructure.Persistence;
using ShippingErp.Infrastructure.Persistence.Repositories;
using ShippingErp.Infrastructure.Shipments;

namespace ShippingErp.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registers the SQL Server DbContext and infrastructure services.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("A database connection string is required.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                sql.EnableRetryOnFailure(); // transient-fault resilience against SQL Server
            }));

        RegisterServices(services);
        return services;
    }

    /// <summary>
    /// Registers the shared infrastructure services without a DbContext. Used by tests
    /// that wire up an in-memory provider themselves.
    /// </summary>
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        RegisterServices(services);
        return services;
    }

    private static void RegisterServices(IServiceCollection services)
    {
        services.AddScoped<IShipmentRepository, ShipmentRepository>();
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddSingleton<IShipmentNumberGenerator, ShipmentNumberGenerator>();
    }
}
