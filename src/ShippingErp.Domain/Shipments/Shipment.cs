namespace ShippingErp.Domain.Shipments;

/// <summary>
/// Aggregate root representing a single shipment. State changes go through the
/// methods on this class so that invariants (valid status transitions, timestamps,
/// audit history) are always enforced — the entity is never left in an illegal state.
/// </summary>
public class Shipment
{
    private readonly List<ShipmentStatusHistory> _statusHistory = new();

    public long Id { get; private set; }
    public string ShipmentNumber { get; private set; } = default!;
    public string CustomerName { get; private set; } = default!;
    public string Origin { get; private set; } = default!;
    public string Destination { get; private set; } = default!;
    public ShipmentMode Mode { get; private set; }
    public ShipmentStatus Status { get; private set; }

    public decimal EstimatedRevenue { get; private set; }
    public decimal EstimatedCost { get; private set; }

    public int BranchId { get; private set; }
    public int AssignedEmployeeId { get; private set; }

    public DateTime ExpectedDepartureDate { get; private set; }
    public DateTime ExpectedArrivalDate { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    /// <summary>Optimistic-concurrency token (maps to SQL Server <c>rowversion</c>).</summary>
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public IReadOnlyCollection<ShipmentStatusHistory> StatusHistory => _statusHistory.AsReadOnly();

    /// <summary>Estimated profit = revenue - cost. Computed, never persisted.</summary>
    public decimal EstimatedProfit => EstimatedRevenue - EstimatedCost;

    // Required by EF Core.
    private Shipment() { }

    /// <summary>
    /// Factory for a brand-new shipment. Enforces the core creation invariants and
    /// sets the initial <see cref="ShipmentStatus.Draft"/> status and timestamps.
    /// </summary>
    public static Shipment Create(
        string shipmentNumber,
        string customerName,
        string origin,
        string destination,
        ShipmentMode mode,
        decimal estimatedRevenue,
        decimal estimatedCost,
        int branchId,
        int assignedEmployeeId,
        DateTime expectedDepartureDate,
        DateTime expectedArrivalDate,
        DateTime utcNow)
    {
        if (estimatedRevenue < 0) throw new ArgumentOutOfRangeException(nameof(estimatedRevenue));
        if (estimatedCost < 0) throw new ArgumentOutOfRangeException(nameof(estimatedCost));
        if (expectedArrivalDate <= expectedDepartureDate)
            throw new ArgumentException("Expected arrival must be later than expected departure.");

        return new Shipment
        {
            ShipmentNumber = shipmentNumber.Trim(),
            CustomerName = customerName.Trim(),
            Origin = origin.Trim(),
            Destination = destination.Trim(),
            Mode = mode,
            Status = ShipmentStatus.Draft,
            EstimatedRevenue = estimatedRevenue,
            EstimatedCost = estimatedCost,
            BranchId = branchId,
            AssignedEmployeeId = assignedEmployeeId,
            ExpectedDepartureDate = expectedDepartureDate.Date,
            ExpectedArrivalDate = expectedArrivalDate.Date,
            CreatedAt = utcNow,
            UpdatedAt = utcNow
        };
    }

    /// <summary>
    /// Transitions the shipment to <paramref name="newStatus"/>, validating the move
    /// against <see cref="ShipmentWorkflow"/> and appending an audit record.
    /// </summary>
    /// <exception cref="InvalidStatusTransitionException">If the transition is not allowed.</exception>
    public void ChangeStatus(ShipmentStatus newStatus, int changedByEmployeeId, string? remarks, DateTime utcNow)
    {
        if (!ShipmentWorkflow.CanTransition(Status, newStatus))
            throw new InvalidStatusTransitionException(Status, newStatus);

        var previous = Status;
        Status = newStatus;
        UpdatedAt = utcNow;
        _statusHistory.Add(new ShipmentStatusHistory(previous, newStatus, changedByEmployeeId, remarks, utcNow));
    }

    /// <summary>
    /// A shipment is delayed when its expected arrival date has passed and it has not
    /// reached a non-operational status (Delivered, Closed, or Cancelled).
    /// </summary>
    public bool IsDelayed(DateTime asOfUtc) =>
        ExpectedArrivalDate.Date < asOfUtc.Date &&
        Status is not (ShipmentStatus.Delivered or ShipmentStatus.Closed or ShipmentStatus.Cancelled);
}
