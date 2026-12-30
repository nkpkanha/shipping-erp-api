using ShippingErp.Domain.Shipments;

namespace ShippingErp.Application.Shipments.Dtos;

/// <summary>
/// Query-string bindable search request. Mapped to
/// <see cref="Models.ShipmentSearchParameters"/> by the service layer.
/// </summary>
public sealed class ShipmentSearchRequest
{
    public string? ShipmentNumber { get; set; }
    public string? Customer { get; set; }
    public string? Origin { get; set; }
    public string? Destination { get; set; }
    public ShipmentMode? Mode { get; set; }
    public ShipmentStatus? Status { get; set; }
    public int? BranchId { get; set; }
    public int? AssignedEmployeeId { get; set; }

    public DateTime? DepartureFrom { get; set; }
    public DateTime? DepartureTo { get; set; }
    public DateTime? ArrivalFrom { get; set; }
    public DateTime? ArrivalTo { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;

    /// <summary>One of <see cref="Models.ShipmentSearchParameters.AllowedSortFields"/>.</summary>
    public string SortBy { get; set; } = "createdAt";
    public bool SortDescending { get; set; } = true;
}
