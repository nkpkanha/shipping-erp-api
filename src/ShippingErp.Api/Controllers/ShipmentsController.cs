using Microsoft.AspNetCore.Mvc;
using ShippingErp.Application.Common.Models;
using ShippingErp.Application.Shipments.Dtos;
using ShippingErp.Application.Shipments.Services;

namespace ShippingErp.Api.Controllers;

[ApiController]
[Route("api/shipments")]
[Produces("application/json")]
public sealed class ShipmentsController : ControllerBase
{
    private readonly IShipmentService _service;

    public ShipmentsController(IShipmentService service) => _service = service;

    [HttpPost]
    [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ShipmentResponse>> Create(
        [FromBody] CreateShipmentRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet("{id:long}", Name = nameof(GetById))]
    [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ShipmentResponse>> GetById(
        long id, [FromQuery] bool includeHistory = false, CancellationToken ct = default)
    {
        var shipment = await _service.GetByIdAsync(id, includeHistory, ct);
        return Ok(shipment);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ShipmentListItemResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<ShipmentListItemResponse>>> Search(
        [FromQuery] ShipmentSearchRequest request, CancellationToken ct)
    {
        var page = await _service.SearchAsync(request, ct);
        return Ok(page);
    }

    [HttpPut("{id:long}/status")]
    [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ShipmentResponse>> UpdateStatus(
        long id, [FromBody] UpdateShipmentStatusRequest request, CancellationToken ct)
    {
        var updated = await _service.UpdateStatusAsync(id, request, ct);
        return Ok(updated);
    }

    [HttpGet("{id:long}/history")]
    [ProducesResponseType(typeof(IReadOnlyList<StatusHistoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<StatusHistoryResponse>>> GetHistory(long id, CancellationToken ct)
    {
        var shipment = await _service.GetByIdAsync(id, includeHistory: true, ct);
        return Ok(shipment.StatusHistory ?? new List<StatusHistoryResponse>());
    }

    /// <summary>Management summary across all shipments (totals, status breakdown, profit, delayed count).</summary>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(ShipmentSummaryResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ShipmentSummaryResponse>> GetSummary(CancellationToken ct)
    {
        var summary = await _service.GetSummaryAsync(ct);
        return Ok(summary);
    }
}
