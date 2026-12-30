namespace ShippingErp.Application.Common.Exceptions;

/// <summary>Raised when a shipment number collides with an existing one. Mapped to HTTP 409.</summary>
public sealed class DuplicateShipmentNumberException : Exception
{
    public string ShipmentNumber { get; }

    public DuplicateShipmentNumberException(string shipmentNumber)
        : base($"A shipment with number '{shipmentNumber}' already exists.")
    {
        ShipmentNumber = shipmentNumber;
    }
}
