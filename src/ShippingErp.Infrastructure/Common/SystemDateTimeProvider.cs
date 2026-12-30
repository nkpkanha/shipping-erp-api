using ShippingErp.Application.Common.Abstractions;

namespace ShippingErp.Infrastructure.Common;

/// <summary>Production clock backed by the real system time (UTC).</summary>
public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
