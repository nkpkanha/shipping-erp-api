using Microsoft.EntityFrameworkCore;
using ShippingErp.Application.Common.Abstractions;
using ShippingErp.Application.Shipments.Services;
using ShippingErp.Application.Shipments.Validators;
using ShippingErp.Infrastructure.Persistence;
using ShippingErp.Infrastructure.Persistence.Repositories;
using ShippingErp.Infrastructure.Shipments;

namespace ShippingErp.Tests.TestSupport;

/// <summary>Builds service-under-test instances wired to a fresh in-memory database.</summary>
public static class TestFactory
{
    public static AppDbContext NewContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"shipping-tests-{Guid.NewGuid()}")
            .EnableSensitiveDataLogging()
            .Options);

    public static ShipmentService CreateService(AppDbContext db, IDateTimeProvider clock) =>
        new(
            new ShipmentRepository(db),
            new ShipmentNumberGenerator(clock),
            clock,
            new CreateShipmentRequestValidator(),
            new UpdateShipmentStatusRequestValidator(),
            new ShipmentSearchRequestValidator());
}
