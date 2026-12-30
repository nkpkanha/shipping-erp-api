namespace ShippingErp.Domain.Shipments;

/// <summary>
/// Single source of truth for the shipment status machine. Keeping the allowed
/// transitions in one place (rather than scattered <c>if</c> statements) makes the
/// workflow easy to read, test, and extend.
/// </summary>
public static class ShipmentWorkflow
{
    /// <summary>Statuses from which a shipment is still "active" / operational.</summary>
    public static readonly IReadOnlySet<ShipmentStatus> ActiveStatuses = new HashSet<ShipmentStatus>
    {
        ShipmentStatus.Draft,
        ShipmentStatus.Booked,
        ShipmentStatus.InTransit,
        ShipmentStatus.CustomsClearance
    };

    /// <summary>Terminal statuses that can never transition to anything else.</summary>
    public static readonly IReadOnlySet<ShipmentStatus> TerminalStatuses = new HashSet<ShipmentStatus>
    {
        ShipmentStatus.Closed,
        ShipmentStatus.Cancelled
    };

    // The explicit transition map. Cancellation is allowed from every active status.
    private static readonly IReadOnlyDictionary<ShipmentStatus, IReadOnlySet<ShipmentStatus>> Allowed =
        new Dictionary<ShipmentStatus, IReadOnlySet<ShipmentStatus>>
        {
            [ShipmentStatus.Draft] = Set(ShipmentStatus.Booked, ShipmentStatus.Cancelled),
            [ShipmentStatus.Booked] = Set(ShipmentStatus.InTransit, ShipmentStatus.Cancelled),
            [ShipmentStatus.InTransit] = Set(ShipmentStatus.CustomsClearance, ShipmentStatus.Cancelled),
            [ShipmentStatus.CustomsClearance] = Set(ShipmentStatus.Delivered, ShipmentStatus.Cancelled),
            [ShipmentStatus.Delivered] = Set(ShipmentStatus.Closed),
            [ShipmentStatus.Closed] = Set(),
            [ShipmentStatus.Cancelled] = Set()
        };

    /// <summary>True when <paramref name="to"/> is a legal next status from <paramref name="from"/>.</summary>
    public static bool CanTransition(ShipmentStatus from, ShipmentStatus to) =>
        from != to && Allowed.TryGetValue(from, out var targets) && targets.Contains(to);

    /// <summary>The set of statuses reachable in one step from <paramref name="from"/>.</summary>
    public static IReadOnlySet<ShipmentStatus> AllowedTransitions(ShipmentStatus from) =>
        Allowed.TryGetValue(from, out var targets) ? targets : Set();

    public static bool IsActive(ShipmentStatus status) => ActiveStatuses.Contains(status);

    public static bool IsTerminal(ShipmentStatus status) => TerminalStatuses.Contains(status);

    private static IReadOnlySet<ShipmentStatus> Set(params ShipmentStatus[] statuses) =>
        new HashSet<ShipmentStatus>(statuses);
}
