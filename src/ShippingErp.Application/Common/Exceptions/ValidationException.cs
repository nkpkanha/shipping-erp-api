namespace ShippingErp.Application.Common.Exceptions;

/// <summary>
/// Aggregates one or more field-level validation failures. Thrown by the service
/// layer after running FluentValidation, and mapped to HTTP 400 with a
/// field -> messages dictionary.
/// </summary>
public sealed class ValidationException : Exception
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }
}
