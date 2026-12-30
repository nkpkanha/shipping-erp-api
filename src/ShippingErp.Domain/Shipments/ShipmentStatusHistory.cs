namespace ShippingErp.Domain.Shipments;

/// <summary>
/// An immutable audit record of a single status change on a shipment.
/// Created only via <see cref="Shipment.ChangeStatus"/>.
/// </summary>
public class ShipmentStatusHistory
{
    public long Id { get; private set; }
    public long ShipmentId { get; private set; }

    public ShipmentStatus PreviousStatus { get; private set; }
    public ShipmentStatus NewStatus { get; private set; }
    public DateTime ChangedAt { get; private set; }
    public int ChangedByEmployeeId { get; private set; }
    public string? Remarks { get; private set; }

    public Shipment? Shipment { get; private set; }

    // Required by EF Core.
    private ShipmentStatusHistory() { }

    internal ShipmentStatusHistory(
        ShipmentStatus previousStatus,
        ShipmentStatus newStatus,
        int changedByEmployeeId,
        string? remarks,
        DateTime changedAtUtc)
    {
        PreviousStatus = previousStatus;
        NewStatus = newStatus;
        ChangedByEmployeeId = changedByEmployeeId;
        Remarks = string.IsNullOrWhiteSpace(remarks) ? null : remarks.Trim();
        ChangedAt = changedAtUtc;
    }
}
