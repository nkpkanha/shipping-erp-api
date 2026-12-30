using ShippingErp.Application.Common.Abstractions;

namespace ShippingErp.Tests.TestSupport;

/// <summary>Deterministic clock for tests. Defaults to a fixed instant; mutate <see cref="UtcNow"/> as needed.</summary>
public sealed class FakeDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow { get; set; } = new DateTime(2026, 1, 15, 10, 0, 0, DateTimeKind.Utc);
}
