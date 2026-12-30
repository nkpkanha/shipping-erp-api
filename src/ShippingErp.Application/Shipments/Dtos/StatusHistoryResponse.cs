namespace ShippingErp.Application.Shipments.Dtos;

/// <summary>A single status-change audit entry.</summary>
public sealed record StatusHistoryResponse
{
    public string PreviousStatus { get; init; } = string.Empty;
    public string NewStatus { get; init; } = string.Empty;
    public DateTime ChangedAt { get; init; }
    public int ChangedByEmployeeId { get; init; }
    public string? Remarks { get; init; }
}
