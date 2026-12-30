using ShippingErp.Application.Common.Abstractions;
using ShippingErp.Application.Shipments.Abstractions;

namespace ShippingErp.Infrastructure.Shipments;

/// <summary>
/// Generates shipment numbers like <c>SHP-20260101-7F3A9C</c>: a date segment for
/// human readability plus a random suffix for uniqueness. The DB unique index is the
/// final guarantee; the service retries on the rare collision.
/// </summary>
public sealed class ShipmentNumberGenerator : IShipmentNumberGenerator
{
    private readonly IDateTimeProvider _clock;

    public ShipmentNumberGenerator(IDateTimeProvider clock) => _clock = clock;

    public string Generate()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        return $"SHP-{_clock.UtcNow:yyyyMMdd}-{suffix}";
    }
}
