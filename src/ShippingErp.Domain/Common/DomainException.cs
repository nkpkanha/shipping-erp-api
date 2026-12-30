namespace ShippingErp.Domain.Common;

/// <summary>
/// Base type for violations of domain invariants / business rules. The API layer
/// translates these into appropriate HTTP responses, so throwing one of these is a
/// clean way for the domain to reject illegal operations without knowing about HTTP.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message) { }
}
