using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ShippingErp.Application.Common.Exceptions;
using ShippingErp.Application.Common.Models;
using ShippingErp.Application.Shipments.Abstractions;
using ShippingErp.Application.Shipments.Models;
using ShippingErp.Domain.Shipments;

namespace ShippingErp.Infrastructure.Persistence.Repositories;

public sealed class ShipmentRepository : IShipmentRepository
{
    // SQL Server error numbers for unique-constraint / unique-index violations.
    private const int UniqueConstraintViolation = 2627;
    private const int UniqueIndexViolation = 2601;

    private readonly AppDbContext _db;

    public ShipmentRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(Shipment shipment, CancellationToken ct = default) =>
        await _db.Shipments.AddAsync(shipment, ct);

    public async Task<Shipment?> GetByIdAsync(long id, bool includeHistory = false, CancellationToken ct = default)
    {
        // Reads are tracked only when we intend to mutate (status update needs tracking
        // + the concurrency token); plain reads use AsNoTracking for efficiency.
        IQueryable<Shipment> query = _db.Shipments;

        if (includeHistory)
            query = query.Include(s => s.StatusHistory);
        else
            query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(s => s.Id == id, ct);
    }

    public Task<bool> ShipmentNumberExistsAsync(string shipmentNumber, CancellationToken ct = default) =>
        _db.Shipments.AsNoTracking().AnyAsync(s => s.ShipmentNumber == shipmentNumber, ct);

    public async Task<PagedResult<Shipment>> SearchAsync(ShipmentSearchParameters p, CancellationToken ct = default)
    {
        // Build a single composable query; everything below runs server-side.
        var query = _db.Shipments.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(p.ShipmentNumber))
            query = query.Where(s => s.ShipmentNumber.Contains(p.ShipmentNumber));
        if (!string.IsNullOrWhiteSpace(p.CustomerName))
            query = query.Where(s => s.CustomerName.Contains(p.CustomerName));
        if (!string.IsNullOrWhiteSpace(p.Origin))
            query = query.Where(s => s.Origin.Contains(p.Origin));
        if (!string.IsNullOrWhiteSpace(p.Destination))
            query = query.Where(s => s.Destination.Contains(p.Destination));
        if (p.Mode.HasValue)
            query = query.Where(s => s.Mode == p.Mode.Value);
        if (p.Status.HasValue)
            query = query.Where(s => s.Status == p.Status.Value);
        if (p.BranchId.HasValue)
            query = query.Where(s => s.BranchId == p.BranchId.Value);
        if (p.AssignedEmployeeId.HasValue)
            query = query.Where(s => s.AssignedEmployeeId == p.AssignedEmployeeId.Value);
        if (p.DepartureFrom.HasValue)
            query = query.Where(s => s.ExpectedDepartureDate >= p.DepartureFrom.Value.Date);
        if (p.DepartureTo.HasValue)
            query = query.Where(s => s.ExpectedDepartureDate <= p.DepartureTo.Value.Date);
        if (p.ArrivalFrom.HasValue)
            query = query.Where(s => s.ExpectedArrivalDate >= p.ArrivalFrom.Value.Date);
        if (p.ArrivalTo.HasValue)
            query = query.Where(s => s.ExpectedArrivalDate <= p.ArrivalTo.Value.Date);

        var totalCount = await query.LongCountAsync(ct);

        query = ApplySort(query, p.SortBy, p.SortDescending);

        var page = Math.Max(1, p.Page);
        var pageSize = Math.Clamp(p.PageSize, 1, 100);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Shipment>(items, page, pageSize, totalCount);
    }

    public async Task<ShipmentSummarySnapshot> GetSummaryAsync(DateTime asOfUtc, CancellationToken ct = default)
    {
        var today = asOfUtc.Date;

        var total = await _db.Shipments.LongCountAsync(ct);

        var countsByStatus = await _db.Shipments
            .GroupBy(s => s.Status)
            .Select(g => new { Status = g.Key, Count = g.LongCount() })
            .ToListAsync(ct);

        // Nullable cast makes the SUM safe when there are no rows (SQL SUM -> NULL -> 0).
        var totalRevenue = await _db.Shipments.SumAsync(s => (decimal?)s.EstimatedRevenue, ct) ?? 0m;
        var totalCost = await _db.Shipments.SumAsync(s => (decimal?)s.EstimatedCost, ct) ?? 0m;

        var delayedCount = await _db.Shipments.LongCountAsync(
            s => s.ExpectedArrivalDate < today
                 && s.Status != ShipmentStatus.Delivered
                 && s.Status != ShipmentStatus.Closed
                 && s.Status != ShipmentStatus.Cancelled,
            ct);

        return new ShipmentSummarySnapshot
        {
            TotalShipments = total,
            CountsByStatus = countsByStatus.ToDictionary(x => x.Status, x => x.Count),
            TotalEstimatedRevenue = totalRevenue,
            TotalEstimatedCost = totalCost,
            DelayedShipmentCount = delayedCount
        };
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConcurrencyConflictException(
                "The shipment was modified by another user. Please reload and try again.");
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            var number = ex.Entries
                .Select(e => e.Entity)
                .OfType<Shipment>()
                .Select(s => s.ShipmentNumber)
                .FirstOrDefault();
            throw new DuplicateShipmentNumberException(number ?? "(unknown)");
        }
    }

    private static IQueryable<Shipment> ApplySort(IQueryable<Shipment> query, string sortBy, bool descending)
    {
        // Explicit whitelist switch — never build ORDER BY from raw user input.
        IOrderedQueryable<Shipment> ordered = (sortBy.ToLowerInvariant(), descending) switch
        {
            ("shipmentnumber", false) => query.OrderBy(s => s.ShipmentNumber),
            ("shipmentnumber", true) => query.OrderByDescending(s => s.ShipmentNumber),
            ("customername", false) => query.OrderBy(s => s.CustomerName),
            ("customername", true) => query.OrderByDescending(s => s.CustomerName),
            ("origin", false) => query.OrderBy(s => s.Origin),
            ("origin", true) => query.OrderByDescending(s => s.Origin),
            ("destination", false) => query.OrderBy(s => s.Destination),
            ("destination", true) => query.OrderByDescending(s => s.Destination),
            ("mode", false) => query.OrderBy(s => s.Mode),
            ("mode", true) => query.OrderByDescending(s => s.Mode),
            ("status", false) => query.OrderBy(s => s.Status),
            ("status", true) => query.OrderByDescending(s => s.Status),
            ("estimatedrevenue", false) => query.OrderBy(s => s.EstimatedRevenue),
            ("estimatedrevenue", true) => query.OrderByDescending(s => s.EstimatedRevenue),
            ("estimatedcost", false) => query.OrderBy(s => s.EstimatedCost),
            ("estimatedcost", true) => query.OrderByDescending(s => s.EstimatedCost),
            ("estimatedprofit", false) => query.OrderBy(s => s.EstimatedRevenue - s.EstimatedCost),
            ("estimatedprofit", true) => query.OrderByDescending(s => s.EstimatedRevenue - s.EstimatedCost),
            ("expecteddeparturedate", false) => query.OrderBy(s => s.ExpectedDepartureDate),
            ("expecteddeparturedate", true) => query.OrderByDescending(s => s.ExpectedDepartureDate),
            ("expectedarrivaldate", false) => query.OrderBy(s => s.ExpectedArrivalDate),
            ("expectedarrivaldate", true) => query.OrderByDescending(s => s.ExpectedArrivalDate),
            ("updatedat", false) => query.OrderBy(s => s.UpdatedAt),
            ("updatedat", true) => query.OrderByDescending(s => s.UpdatedAt),
            ("createdat", false) => query.OrderBy(s => s.CreatedAt),
            _ => query.OrderByDescending(s => s.CreatedAt) // default: newest first
        };

        // Stable tiebreaker so paging is deterministic.
        return ordered.ThenBy(s => s.Id);
    }

    private static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException is SqlException sql &&
        sql.Number is UniqueConstraintViolation or UniqueIndexViolation;
}
