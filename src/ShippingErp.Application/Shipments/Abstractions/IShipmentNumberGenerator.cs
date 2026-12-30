namespace ShippingErp.Application.Shipments.Abstractions;

/// <summary>Generates unique, human-readable shipment numbers (e.g. <c>SHP-20260101-ABC123</c>).</summary>
public interface IShipmentNumberGenerator
{
    string Generate();
}
