using ShippingErp.Application.Shipments.Dtos;
using ShippingErp.Application.Shipments.Models;
using ShippingErp.Domain.Shipments;

namespace ShippingErp.Application.Shipments.Mapping;

/// <summary>
/// Hand-written mapping between domain entities and API DTOs. Explicit mapping keeps
/// the translation obvious and dependency-free (no reflection-based mapper needed for
/// a model this size).
/// </summary>
public static class ShipmentMapper
{
    public static ShipmentResponse ToResponse(Shipment s, DateTime asOfUtc, bool includeHistory)
    {
        return new ShipmentResponse
        {
            Id = s.Id,
            ShipmentNumber = s.ShipmentNumber,
            CustomerName = s.CustomerName,
            Origin = s.Origin,
            Destination = s.Destination,
            Mode = s.Mode.ToString(),
            Status = s.Status.ToString(),
            EstimatedRevenue = s.EstimatedRevenue,
            EstimatedCost = s.EstimatedCost,
            EstimatedProfit = s.EstimatedProfit,
            BranchId = s.BranchId,
            AssignedEmployeeId = s.AssignedEmployeeId,
            ExpectedDepartureDate = s.ExpectedDepartureDate,
            ExpectedArrivalDate = s.ExpectedArrivalDate,
            CreatedAt = s.CreatedAt,
            UpdatedAt = s.UpdatedAt,
            IsDelayed = s.IsDelayed(asOfUtc),
            StatusHistory = includeHistory
                ? s.StatusHistory
                    .OrderBy(h => h.ChangedAt)
                    .Select(ToHistoryResponse)
                    .ToList()
                : null
        };
    }

    public static ShipmentListItemResponse ToListItem(Shipment s, DateTime asOfUtc) => new()
    {
        Id = s.Id,
        ShipmentNumber = s.ShipmentNumber,
        CustomerName = s.CustomerName,
        Origin = s.Origin,
        Destination = s.Destination,
        Mode = s.Mode.ToString(),
        Status = s.Status.ToString(),
        EstimatedRevenue = s.EstimatedRevenue,
        EstimatedCost = s.EstimatedCost,
        EstimatedProfit = s.EstimatedProfit,
        BranchId = s.BranchId,
        AssignedEmployeeId = s.AssignedEmployeeId,
        ExpectedDepartureDate = s.ExpectedDepartureDate,
        ExpectedArrivalDate = s.ExpectedArrivalDate,
        IsDelayed = s.IsDelayed(asOfUtc)
    };

    public static StatusHistoryResponse ToHistoryResponse(ShipmentStatusHistory h) => new()
    {
        PreviousStatus = h.PreviousStatus.ToString(),
        NewStatus = h.NewStatus.ToString(),
        ChangedAt = h.ChangedAt,
        ChangedByEmployeeId = h.ChangedByEmployeeId,
        Remarks = h.Remarks
    };

    public static ShipmentSummaryResponse ToSummaryResponse(ShipmentSummarySnapshot snapshot, DateTime generatedAtUtc)
    {
        // Ensure every status appears, even with a zero count, for a stable response shape.
        var byStatus = Enum.GetValues<ShipmentStatus>()
            .ToDictionary(
                status => status.ToString(),
                status => snapshot.CountsByStatus.TryGetValue(status, out var c) ? c : 0L);

        return new ShipmentSummaryResponse
        {
            TotalShipments = snapshot.TotalShipments,
            ShipmentsByStatus = byStatus,
            TotalEstimatedRevenue = snapshot.TotalEstimatedRevenue,
            TotalEstimatedCost = snapshot.TotalEstimatedCost,
            TotalEstimatedProfit = snapshot.TotalEstimatedProfit,
            DelayedShipmentCount = snapshot.DelayedShipmentCount,
            GeneratedAtUtc = generatedAtUtc
        };
    }
}
