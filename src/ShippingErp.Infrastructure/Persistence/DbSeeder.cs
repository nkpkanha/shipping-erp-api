using Microsoft.EntityFrameworkCore;
using ShippingErp.Application.Common.Abstractions;
using ShippingErp.Domain.Shipments;

namespace ShippingErp.Infrastructure.Persistence;

/// <summary>Seeds a handful of varied sample shipments so the API is useful to explore on first run.</summary>
public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, IDateTimeProvider clock, CancellationToken ct = default)
    {
        if (await db.Shipments.AnyAsync(ct))
            return;

        var now = clock.UtcNow;
        var seeds = new List<Shipment>();

        // A spread of modes, branches and statuses, including one already-delayed shipment.
        var draft = Shipment.Create("SHP-SEED-000001", "Acme Imports", "Shanghai", "Rotterdam",
            ShipmentMode.Sea, 42000m, 31000m, 1, 101, now.AddDays(3), now.AddDays(35), now);
        seeds.Add(draft);

        var booked = Shipment.Create("SHP-SEED-000002", "Globex Logistics", "Dubai", "Mumbai",
            ShipmentMode.Air, 18000m, 12500m, 1, 102, now.AddDays(1), now.AddDays(4), now);
        booked.ChangeStatus(ShipmentStatus.Booked, 102, "Confirmed by customer", now);
        seeds.Add(booked);

        var inTransit = Shipment.Create("SHP-SEED-000003", "Initech Trading", "Hamburg", "New York",
            ShipmentMode.Sea, 56000m, 40000m, 2, 103, now.AddDays(-5), now.AddDays(20), now);
        inTransit.ChangeStatus(ShipmentStatus.Booked, 103, null, now);
        inTransit.ChangeStatus(ShipmentStatus.InTransit, 103, "Departed on schedule", now);
        seeds.Add(inTransit);

        var delivered = Shipment.Create("SHP-SEED-000004", "Umbrella Co", "Singapore", "Sydney",
            ShipmentMode.Road, 9000m, 7000m, 2, 104, now.AddDays(-20), now.AddDays(-2), now);
        delivered.ChangeStatus(ShipmentStatus.Booked, 104, null, now);
        delivered.ChangeStatus(ShipmentStatus.InTransit, 104, null, now);
        delivered.ChangeStatus(ShipmentStatus.CustomsClearance, 104, null, now);
        delivered.ChangeStatus(ShipmentStatus.Delivered, 104, "Delivered to warehouse", now);
        seeds.Add(delivered);

        // Delayed: arrival date already passed but still in transit.
        var delayed = Shipment.Create("SHP-SEED-000005", "Stark Freight", "Chicago", "Toronto",
            ShipmentMode.Rail, 15000m, 11000m, 3, 105, now.AddDays(-15), now.AddDays(-3), now);
        delayed.ChangeStatus(ShipmentStatus.Booked, 105, null, now);
        delayed.ChangeStatus(ShipmentStatus.InTransit, 105, "Running behind due to weather", now);
        seeds.Add(delayed);

        var cancelled = Shipment.Create("SHP-SEED-000006", "Wayne Enterprises", "London", "Paris",
            ShipmentMode.Road, 5000m, 3000m, 3, 106, now.AddDays(2), now.AddDays(5), now);
        cancelled.ChangeStatus(ShipmentStatus.Cancelled, 106, "Customer cancelled order", now);
        seeds.Add(cancelled);

        db.Shipments.AddRange(seeds);
        await db.SaveChangesAsync(ct);
    }
}
