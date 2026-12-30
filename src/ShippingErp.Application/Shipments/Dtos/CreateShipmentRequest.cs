using ShippingErp.Domain.Shipments;

namespace ShippingErp.Application.Shipments.Dtos;

/// <summary>Payload for creating a shipment.</summary>
public sealed class CreateShipmentRequest
{
    /// <summary>
    /// Optional caller-supplied number. When omitted, the server generates a unique one.
    /// When supplied, it must be unique.
    /// </summary>
    public string? ShipmentNumber { get; set; }

    public string CustomerName { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public ShipmentMode Mode { get; set; }

    public decimal EstimatedRevenue { get; set; }
    public decimal EstimatedCost { get; set; }

    public int BranchId { get; set; }
    public int AssignedEmployeeId { get; set; }

    public DateTime ExpectedDepartureDate { get; set; }
    public DateTime ExpectedArrivalDate { get; set; }
}
