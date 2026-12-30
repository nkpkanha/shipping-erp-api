using ShippingErp.Domain.Shipments;

namespace ShippingErp.Application.Shipments.Models;

/// <summary>
/// Persistence-neutral description of a shipment search: filters, paging and sort.
/// The repository translates this into a single efficient, DB-side query.
/// </summary>
public sealed class ShipmentSearchParameters
{
    // --- Filters (all optional) ---
    public string? ShipmentNumber { get; init; }
    public string? CustomerName { get; init; }
    public string? Origin { get; init; }
    public string? Destination { get; init; }
    public ShipmentMode? Mode { get; init; }
    public ShipmentStatus? Status { get; init; }
    public int? BranchId { get; init; }
    public int? AssignedEmployeeId { get; init; }
    public DateTime? DepartureFrom { get; init; }
    public DateTime? DepartureTo { get; init; }
    public DateTime? ArrivalFrom { get; init; }
    public DateTime? ArrivalTo { get; init; }

    // --- Paging ---
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;

    // --- Sorting ---
    /// <summary>Whitelisted sort field (see <see cref="AllowedSortFields"/>). Defaults to CreatedAt.</summary>
    public string SortBy { get; init; } = "createdAt";
    public bool SortDescending { get; init; } = true;

    /// <summary>Sort fields the API is willing to order by (guards against arbitrary/unsafe sorting).</summary>
    public static readonly IReadOnlySet<string> AllowedSortFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "shipmentNumber", "customerName", "origin", "destination", "mode", "status",
        "estimatedRevenue", "estimatedCost", "estimatedProfit",
        "expectedDepartureDate", "expectedArrivalDate", "createdAt", "updatedAt"
    };
}
