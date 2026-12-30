namespace ShippingErp.Application.Common.Abstractions;

/// <summary>
/// Abstraction over the system clock so that time-dependent logic (timestamps,
/// delayed-shipment calculations) is deterministic and unit-testable.
/// </summary>
public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
