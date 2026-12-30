using FluentValidation;
using ShippingErp.Application.Shipments.Dtos;

namespace ShippingErp.Application.Shipments.Validators;

public sealed class UpdateShipmentStatusRequestValidator : AbstractValidator<UpdateShipmentStatusRequest>
{
    public UpdateShipmentStatusRequestValidator()
    {
        RuleFor(x => x.NewStatus)
            .IsInEnum().WithMessage("NewStatus is not a recognised shipment status.");

        RuleFor(x => x.ChangedByEmployeeId)
            .GreaterThan(0).WithMessage("ChangedByEmployeeId is required.");

        RuleFor(x => x.Remarks)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.Remarks));
    }
}
