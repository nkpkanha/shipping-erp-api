using FluentValidation;
using ShippingErp.Application.Shipments.Dtos;

namespace ShippingErp.Application.Shipments.Validators;

public sealed class CreateShipmentRequestValidator : AbstractValidator<CreateShipmentRequest>
{
    public CreateShipmentRequestValidator()
    {
        RuleFor(x => x.ShipmentNumber)
            .MaximumLength(40)
            .When(x => !string.IsNullOrWhiteSpace(x.ShipmentNumber));

        RuleFor(x => x.CustomerName)
            .NotEmpty().MaximumLength(200);

        RuleFor(x => x.Origin)
            .NotEmpty().MaximumLength(120);

        RuleFor(x => x.Destination)
            .NotEmpty().MaximumLength(120);

        RuleFor(x => x.Mode)
            .IsInEnum().WithMessage("Mode must be one of Air, Sea, Road, Rail.");

        RuleFor(x => x.EstimatedRevenue)
            .GreaterThanOrEqualTo(0).WithMessage("Estimated revenue cannot be negative.");

        RuleFor(x => x.EstimatedCost)
            .GreaterThanOrEqualTo(0).WithMessage("Estimated cost cannot be negative.");

        RuleFor(x => x.BranchId)
            .GreaterThan(0);

        RuleFor(x => x.AssignedEmployeeId)
            .GreaterThan(0);

        RuleFor(x => x.ExpectedDepartureDate)
            .NotEmpty();

        RuleFor(x => x.ExpectedArrivalDate)
            .NotEmpty()
            .GreaterThan(x => x.ExpectedDepartureDate)
            .WithMessage("Expected arrival date must be later than the expected departure date.");
    }
}
