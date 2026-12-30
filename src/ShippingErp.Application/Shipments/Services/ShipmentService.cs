using FluentValidation;
using ShippingErp.Application.Common.Abstractions;
using ShippingErp.Application.Common.Exceptions;
using ShippingErp.Application.Common.Models;
using ShippingErp.Application.Shipments.Abstractions;
using ShippingErp.Application.Shipments.Dtos;
using ShippingErp.Application.Shipments.Mapping;
using ShippingErp.Application.Shipments.Models;
using ShippingErp.Domain.Shipments;
using ValidationException = ShippingErp.Application.Common.Exceptions.ValidationException;

namespace ShippingErp.Application.Shipments.Services;

public sealed class ShipmentService : IShipmentService
{
    private readonly IShipmentRepository _repository;
    private readonly IShipmentNumberGenerator _numberGenerator;
    private readonly IDateTimeProvider _clock;
    private readonly IValidator<CreateShipmentRequest> _createValidator;
    private readonly IValidator<UpdateShipmentStatusRequest> _statusValidator;
    private readonly IValidator<ShipmentSearchRequest> _searchValidator;

    public ShipmentService(
        IShipmentRepository repository,
        IShipmentNumberGenerator numberGenerator,
        IDateTimeProvider clock,
        IValidator<CreateShipmentRequest> createValidator,
        IValidator<UpdateShipmentStatusRequest> statusValidator,
        IValidator<ShipmentSearchRequest> searchValidator)
    {
        _repository = repository;
        _numberGenerator = numberGenerator;
        _clock = clock;
        _createValidator = createValidator;
        _statusValidator = statusValidator;
        _searchValidator = searchValidator;
    }

    public async Task<ShipmentResponse> CreateAsync(CreateShipmentRequest request, CancellationToken ct = default)
    {
        await ValidateAsync(_createValidator, request, ct);

        var shipmentNumber = string.IsNullOrWhiteSpace(request.ShipmentNumber)
            ? await GenerateUniqueNumberAsync(ct)
            : request.ShipmentNumber.Trim();

        if (!string.IsNullOrWhiteSpace(request.ShipmentNumber) &&
            await _repository.ShipmentNumberExistsAsync(shipmentNumber, ct))
        {
            throw new DuplicateShipmentNumberException(shipmentNumber);
        }

        var now = _clock.UtcNow;
        var shipment = Shipment.Create(
            shipmentNumber,
            request.CustomerName,
            request.Origin,
            request.Destination,
            request.Mode,
            request.EstimatedRevenue,
            request.EstimatedCost,
            request.BranchId,
            request.AssignedEmployeeId,
            request.ExpectedDepartureDate,
            request.ExpectedArrivalDate,
            now);

        await _repository.AddAsync(shipment, ct);
        await _repository.SaveChangesAsync(ct); // repo translates a unique-index clash to DuplicateShipmentNumberException

        return ShipmentMapper.ToResponse(shipment, now, includeHistory: false);
    }

    public async Task<ShipmentResponse> GetByIdAsync(long id, bool includeHistory = false, CancellationToken ct = default)
    {
        var shipment = await _repository.GetByIdAsync(id, includeHistory, ct)
            ?? throw new NotFoundException(nameof(Shipment), id);

        return ShipmentMapper.ToResponse(shipment, _clock.UtcNow, includeHistory);
    }

    public async Task<PagedResult<ShipmentListItemResponse>> SearchAsync(ShipmentSearchRequest request, CancellationToken ct = default)
    {
        await ValidateAsync(_searchValidator, request, ct);

        var parameters = new ShipmentSearchParameters
        {
            ShipmentNumber = Trim(request.ShipmentNumber),
            CustomerName = Trim(request.Customer),
            Origin = Trim(request.Origin),
            Destination = Trim(request.Destination),
            Mode = request.Mode,
            Status = request.Status,
            BranchId = request.BranchId,
            AssignedEmployeeId = request.AssignedEmployeeId,
            DepartureFrom = request.DepartureFrom,
            DepartureTo = request.DepartureTo,
            ArrivalFrom = request.ArrivalFrom,
            ArrivalTo = request.ArrivalTo,
            Page = request.Page,
            PageSize = request.PageSize,
            SortBy = string.IsNullOrWhiteSpace(request.SortBy) ? "createdAt" : request.SortBy,
            SortDescending = request.SortDescending
        };

        var page = await _repository.SearchAsync(parameters, ct);
        var now = _clock.UtcNow;

        var items = page.Items.Select(s => ShipmentMapper.ToListItem(s, now)).ToList();
        return new PagedResult<ShipmentListItemResponse>(items, page.Page, page.PageSize, page.TotalCount);
    }

    public async Task<ShipmentResponse> UpdateStatusAsync(long id, UpdateShipmentStatusRequest request, CancellationToken ct = default)
    {
        await ValidateAsync(_statusValidator, request, ct);

        var shipment = await _repository.GetByIdAsync(id, includeHistory: true, ct)
            ?? throw new NotFoundException(nameof(Shipment), id);

        var now = _clock.UtcNow;
        // Domain enforces the legal-transition rule and records the audit entry.
        shipment.ChangeStatus(request.NewStatus, request.ChangedByEmployeeId, request.Remarks, now);

        await _repository.SaveChangesAsync(ct); // repo translates a concurrency clash to ConcurrencyConflictException

        return ShipmentMapper.ToResponse(shipment, now, includeHistory: true);
    }

    public async Task<ShipmentSummaryResponse> GetSummaryAsync(CancellationToken ct = default)
    {
        var now = _clock.UtcNow;
        var snapshot = await _repository.GetSummaryAsync(now, ct);
        return ShipmentMapper.ToSummaryResponse(snapshot, now);
    }

    private async Task<string> GenerateUniqueNumberAsync(CancellationToken ct)
    {
        // A handful of attempts is more than enough given the random suffix; the DB
        // unique index remains the ultimate guarantee.
        for (var attempt = 0; attempt < 5; attempt++)
        {
            var candidate = _numberGenerator.Generate();
            if (!await _repository.ShipmentNumberExistsAsync(candidate, ct))
                return candidate;
        }

        throw new InvalidOperationException("Unable to generate a unique shipment number after several attempts.");
    }

    private static async Task ValidateAsync<T>(IValidator<T> validator, T instance, CancellationToken ct)
    {
        var result = await validator.ValidateAsync(instance, ct);
        if (result.IsValid) return;

        var errors = result.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

        throw new ValidationException(errors);
    }

    private static string? Trim(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
