using ShippingErp.Domain.Common;

namespace ShippingErp.Domain.Shipments;

/// <summary>Raised when an attempt is made to move a shipment through an illegal status transition.</summary>
public sealed class InvalidStatusTransitionException : DomainException
{
    public ShipmentStatus From { get; }
    public ShipmentStatus To { get; }

    public InvalidStatusTransitionException(ShipmentStatus from, ShipmentStatus to)
        : base($"Cannot change shipment status from '{from}' to '{to}'. " +
               $"Allowed next statuses: {FormatAllowed(from)}.")
    {
        From = from;
        To = to;
    }

    private static string FormatAllowed(ShipmentStatus from)
    {
        var allowed = ShipmentWorkflow.AllowedTransitions(from);
        return allowed.Count == 0 ? "none (terminal status)" : string.Join(", ", allowed);
    }
}
