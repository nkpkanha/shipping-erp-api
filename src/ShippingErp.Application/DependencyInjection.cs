using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ShippingErp.Application.Shipments.Services;

namespace ShippingErp.Application;

public static class DependencyInjection
{
    /// <summary>Registers application services and all FluentValidation validators in this assembly.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly, ServiceLifetime.Scoped);
        services.AddScoped<IShipmentService, ShipmentService>();
        return services;
    }
}
