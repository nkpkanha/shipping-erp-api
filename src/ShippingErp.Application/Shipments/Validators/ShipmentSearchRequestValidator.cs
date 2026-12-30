using FluentValidation;
using ShippingErp.Application.Shipments.Dtos;
using ShippingErp.Application.Shipments.Models;

namespace ShippingErp.Application.Shipments.Validators;

public sealed class ShipmentSearchRequestValidator : AbstractValidator<ShipmentSearchRequest>
{
    public ShipmentSearchRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("PageSize must be between 1 and 100.");

        RuleFor(x => x.SortBy)
            .Must(sort => string.IsNullOrWhiteSpace(sort) || ShipmentSearchParameters.AllowedSortFields.Contains(sort))
            .WithMessage(_ => $"SortBy must be one of: {string.Join(", ", ShipmentSearchParameters.AllowedSortFields)}.");

        RuleFor(x => x.DepartureTo)
            .GreaterThanOrEqualTo(x => x.DepartureFrom!.Value)
            .When(x => x.DepartureFrom.HasValue && x.DepartureTo.HasValue)
            .WithMessage("DepartureTo must be on or after DepartureFrom.");

        RuleFor(x => x.ArrivalTo)
            .GreaterThanOrEqualTo(x => x.ArrivalFrom!.Value)
            .When(x => x.ArrivalFrom.HasValue && x.ArrivalTo.HasValue)
            .WithMessage("ArrivalTo must be on or after ArrivalFrom.");
    }
}
