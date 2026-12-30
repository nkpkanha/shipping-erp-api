using FluentAssertions;
using ShippingErp.Application.Common.Exceptions;
using ShippingErp.Application.Shipments.Dtos;
using ShippingErp.Domain.Shipments;
using ShippingErp.Tests.TestSupport;
using Xunit;
using ValidationException = ShippingErp.Application.Common.Exceptions.ValidationException;

namespace ShippingErp.Tests.Application;

public class ShipmentServiceTests
{
    private readonly FakeDateTimeProvider _clock = new();

    private CreateShipmentRequest ValidCreate(string? number = null) => new()
    {
        ShipmentNumber = number,
        CustomerName = "Acme Imports",
        Origin = "Shanghai",
        Destination = "Rotterdam",
        Mode = ShipmentMode.Sea,
        EstimatedRevenue = 42000m,
        EstimatedCost = 31000m,
        BranchId = 1,
        AssignedEmployeeId = 101,
        ExpectedDepartureDate = _clock.UtcNow.AddDays(2),
        ExpectedArrivalDate = _clock.UtcNow.AddDays(30)
    };

    [Fact]
    public async Task CreateAsync_persists_shipment_with_generated_number_and_draft_status()
    {
        await using var db = TestFactory.NewContext();
        var service = TestFactory.CreateService(db, _clock);

        var result = await service.CreateAsync(ValidCreate());

        result.Id.Should().BeGreaterThan(0);
        result.ShipmentNumber.Should().StartWith("SHP-");
        result.Status.Should().Be(nameof(ShipmentStatus.Draft));
        result.EstimatedProfit.Should().Be(11000m);
        (await db.Shipments.FindAsync(result.Id)).Should().NotBeNull();
    }

    [Fact]
    public async Task CreateAsync_rejects_arrival_not_after_departure()
    {
        await using var db = TestFactory.NewContext();
        var service = TestFactory.CreateService(db, _clock);

        var request = ValidCreate();
        request.ExpectedArrivalDate = request.ExpectedDepartureDate; // not later

        var act = () => service.CreateAsync(request);

        (await act.Should().ThrowAsync<ValidationException>())
            .Which.Errors.Should().ContainKey(nameof(CreateShipmentRequest.ExpectedArrivalDate));
    }

    [Fact]
    public async Task CreateAsync_rejects_negative_revenue()
    {
        await using var db = TestFactory.NewContext();
        var service = TestFactory.CreateService(db, _clock);

        var request = ValidCreate();
        request.EstimatedRevenue = -5m;

        await service.Invoking(_ => service.CreateAsync(request))
            .Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task CreateAsync_rejects_duplicate_shipment_number()
    {
        await using var db = TestFactory.NewContext();
        var service = TestFactory.CreateService(db, _clock);

        await service.CreateAsync(ValidCreate("SHP-DUP-1"));

        await service.Invoking(_ => service.CreateAsync(ValidCreate("SHP-DUP-1")))
            .Should().ThrowAsync<DuplicateShipmentNumberException>();
    }

    [Fact]
    public async Task UpdateStatusAsync_rejects_invalid_transition()
    {
        await using var db = TestFactory.NewContext();
        var service = TestFactory.CreateService(db, _clock);
        var created = await service.CreateAsync(ValidCreate());

        var request = new UpdateShipmentStatusRequest
        {
            NewStatus = ShipmentStatus.Delivered, // illegal from Draft
            ChangedByEmployeeId = 101
        };

        await service.Invoking(_ => service.UpdateStatusAsync(created.Id, request))
            .Should().ThrowAsync<InvalidStatusTransitionException>();
    }

    [Fact]
    public async Task UpdateStatusAsync_valid_transition_records_history()
    {
        await using var db = TestFactory.NewContext();
        var service = TestFactory.CreateService(db, _clock);
        var created = await service.CreateAsync(ValidCreate());

        var updated = await service.UpdateStatusAsync(created.Id, new UpdateShipmentStatusRequest
        {
            NewStatus = ShipmentStatus.Booked,
            ChangedByEmployeeId = 101,
            Remarks = "Confirmed"
        });

        updated.Status.Should().Be(nameof(ShipmentStatus.Booked));
        updated.StatusHistory.Should().ContainSingle();
    }

    [Fact]
    public async Task UpdateStatusAsync_unknown_id_throws_not_found()
    {
        await using var db = TestFactory.NewContext();
        var service = TestFactory.CreateService(db, _clock);

        await service.Invoking(_ => service.UpdateStatusAsync(999, new UpdateShipmentStatusRequest
        {
            NewStatus = ShipmentStatus.Booked,
            ChangedByEmployeeId = 1
        })).Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task GetSummaryAsync_computes_totals_profit_and_delayed_count()
    {
        await using var db = TestFactory.NewContext();
        var service = TestFactory.CreateService(db, _clock);

        // Two on-time shipments.
        await service.CreateAsync(ValidCreate());               // rev 42000 / cost 31000
        await service.CreateAsync(ValidCreate());               // rev 42000 / cost 31000

        // One delayed: arrival in the past, still active.
        var delayed = ValidCreate();
        delayed.ExpectedDepartureDate = _clock.UtcNow.AddDays(-20);
        delayed.ExpectedArrivalDate = _clock.UtcNow.AddDays(-5);
        await service.CreateAsync(delayed);

        var summary = await service.GetSummaryAsync();

        summary.TotalShipments.Should().Be(3);
        summary.TotalEstimatedRevenue.Should().Be(126000m);
        summary.TotalEstimatedCost.Should().Be(93000m);
        summary.TotalEstimatedProfit.Should().Be(33000m);
        summary.DelayedShipmentCount.Should().Be(1);
        summary.ShipmentsByStatus[nameof(ShipmentStatus.Draft)].Should().Be(3);
        summary.ShipmentsByStatus[nameof(ShipmentStatus.Closed)].Should().Be(0);
    }

    [Fact]
    public async Task SearchAsync_filters_by_status_and_paginates()
    {
        await using var db = TestFactory.NewContext();
        var service = TestFactory.CreateService(db, _clock);

        for (var i = 0; i < 5; i++)
            await service.CreateAsync(ValidCreate());

        // Move one shipment to Booked so we can filter on it.
        var all = await service.SearchAsync(new ShipmentSearchRequest { PageSize = 100 });
        await service.UpdateStatusAsync(all.Items[0].Id, new UpdateShipmentStatusRequest
        {
            NewStatus = ShipmentStatus.Booked,
            ChangedByEmployeeId = 1
        });

        var booked = await service.SearchAsync(new ShipmentSearchRequest { Status = ShipmentStatus.Booked });
        booked.TotalCount.Should().Be(1);

        var firstPage = await service.SearchAsync(new ShipmentSearchRequest { Page = 1, PageSize = 2 });
        firstPage.Items.Should().HaveCount(2);
        firstPage.TotalCount.Should().Be(5);
        firstPage.TotalPages.Should().Be(3);
        firstPage.HasNext.Should().BeTrue();
    }
}
