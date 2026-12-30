namespace ShippingErp.Domain.Shipments;

/// <summary>
/// Lifecycle status of a shipment.
/// Happy path: Draft -> Booked -> InTransit -> CustomsClearance -> Delivered -> Closed.
/// Any active shipment may be Cancelled. Closed and Cancelled are terminal.
/// </summary>
public enum ShipmentStatus
{
    Draft = 1,
    Booked = 2,
    InTransit = 3,
    CustomsClearance = 4,
    Delivered = 5,
    Closed = 6,
    Cancelled = 7
}
