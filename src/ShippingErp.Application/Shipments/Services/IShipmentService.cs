using ShippingErp.Application.Common.Models;
using ShippingErp.Application.Shipments.Dtos;

namespace ShippingErp.Application.Shipments.Services;

/// <summary>Use-case orchestration for shipments. Controllers delegate entirely to this.</summary>
public interface IShipmentService
{
    Task<ShipmentResponse> CreateAsync(CreateShipmentRequest request, CancellationToken ct = default);

    Task<ShipmentResponse> GetByIdAsync(long id, bool includeHistory = false, CancellationToken ct = default);

    Task<PagedResult<ShipmentListItemResponse>> SearchAsync(ShipmentSearchRequest request, CancellationToken ct = default);

    Task<ShipmentResponse> UpdateStatusAsync(long id, UpdateShipmentStatusRequest request, CancellationToken ct = default);

    Task<ShipmentSummaryResponse> GetSummaryAsync(CancellationToken ct = default);
}
