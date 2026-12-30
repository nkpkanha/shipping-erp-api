using ShippingErp.Domain.Shipments;

namespace ShippingErp.Application.Shipments.Dtos;

/// <summary>Payload for changing a shipment's status.</summary>
public sealed class UpdateShipmentStatusRequest
{
    public ShipmentStatus NewStatus { get; set; }

    /// <summary>Employee/user performing the change (recorded in the status history).</summary>
    public int ChangedByEmployeeId { get; set; }

    public string? Remarks { get; set; }
}
