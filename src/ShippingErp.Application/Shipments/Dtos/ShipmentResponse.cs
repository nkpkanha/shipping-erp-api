namespace ShippingErp.Application.Shipments.Dtos;

/// <summary>Full shipment representation returned by read endpoints.</summary>
public sealed record ShipmentResponse
{
    public long Id { get; init; }
    public string ShipmentNumber { get; init; } = string.Empty;
    public string CustomerName { get; init; } = string.Empty;
    public string Origin { get; init; } = string.Empty;
    public string Destination { get; init; } = string.Empty;
    public string Mode { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;

    public decimal EstimatedRevenue { get; init; }
    public decimal EstimatedCost { get; init; }
    public decimal EstimatedProfit { get; init; }

    public int BranchId { get; init; }
    public int AssignedEmployeeId { get; init; }

    public DateTime ExpectedDepartureDate { get; init; }
    public DateTime ExpectedArrivalDate { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }

    public bool IsDelayed { get; init; }

    /// <summary>Populated only when the status history is explicitly requested.</summary>
    public IReadOnlyList<StatusHistoryResponse>? StatusHistory { get; init; }
}
