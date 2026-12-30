using ShippingErp.Domain.Shipments;

namespace ShippingErp.Application.Shipments.Models;

/// <summary>
/// Aggregated figures for the management summary, computed DB-side by the repository.
/// Kept separate from the API response DTO so the persistence layer never depends on
/// API shapes.
/// </summary>
public sealed class ShipmentSummarySnapshot
{
    public long TotalShipments { get; init; }
    public IReadOnlyDictionary<ShipmentStatus, long> CountsByStatus { get; init; }
        = new Dictionary<ShipmentStatus, long>();
    public decimal TotalEstimatedRevenue { get; init; }
    public decimal TotalEstimatedCost { get; init; }
    public long DelayedShipmentCount { get; init; }

    public decimal TotalEstimatedProfit => TotalEstimatedRevenue - TotalEstimatedCost;
}
