namespace ShippingErp.Application.Shipments.Dtos;

/// <summary>Management summary across all shipments.</summary>
public sealed record ShipmentSummaryResponse
{
    public long TotalShipments { get; init; }

    /// <summary>Count of shipments per status (status name -> count). Includes zero-count statuses.</summary>
    public IReadOnlyDictionary<string, long> ShipmentsByStatus { get; init; }
        = new Dictionary<string, long>();

    public decimal TotalEstimatedRevenue { get; init; }
    public decimal TotalEstimatedCost { get; init; }
    public decimal TotalEstimatedProfit { get; init; }
    public long DelayedShipmentCount { get; init; }
    public DateTime GeneratedAtUtc { get; init; }
}
