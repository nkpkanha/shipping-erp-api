using ShippingErp.Application.Common.Models;
using ShippingErp.Application.Shipments.Models;
using ShippingErp.Domain.Shipments;

namespace ShippingErp.Application.Shipments.Abstractions;

/// <summary>
/// Persistence boundary for shipments. Implemented in the Infrastructure layer with
/// EF Core; all filtering, paging, sorting and aggregation happen at the database.
/// </summary>
public interface IShipmentRepository
{
    Task AddAsync(Shipment shipment, CancellationToken ct = default);

    /// <summary>Loads a shipment by id, optionally including its status history.</summary>
    Task<Shipment?> GetByIdAsync(long id, bool includeHistory = false, CancellationToken ct = default);

    Task<bool> ShipmentNumberExistsAsync(string shipmentNumber, CancellationToken ct = default);

    /// <summary>Runs a filtered, sorted, paged query entirely at the database level.</summary>
    Task<PagedResult<Shipment>> SearchAsync(ShipmentSearchParameters parameters, CancellationToken ct = default);

    /// <summary>Computes the management summary with DB-side aggregation.</summary>
    Task<ShipmentSummarySnapshot> GetSummaryAsync(DateTime asOfUtc, CancellationToken ct = default);

    /// <summary>Persists pending changes (acts as a minimal unit of work).</summary>
    Task SaveChangesAsync(CancellationToken ct = default);
}
