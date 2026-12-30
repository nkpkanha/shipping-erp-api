namespace ShippingErp.Application.Common.Exceptions;

/// <summary>
/// Raised when an optimistic-concurrency check fails (another user updated the same
/// record first). Mapped to HTTP 409 so the client can reload and retry.
/// </summary>
public sealed class ConcurrencyConflictException : Exception
{
    public ConcurrencyConflictException(string message) : base(message) { }
}
