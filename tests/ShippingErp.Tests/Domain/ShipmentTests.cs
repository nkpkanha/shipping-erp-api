using FluentAssertions;
using ShippingErp.Domain.Shipments;
using Xunit;

namespace ShippingErp.Tests.Domain;

public class ShipmentTests
{
    private static readonly DateTime Now = new(2026, 1, 15, 10, 0, 0, DateTimeKind.Utc);

    private static Shipment NewShipment() => Shipment.Create(
        "SHP-TEST-1", "Acme", "Shanghai", "Rotterdam", ShipmentMode.Sea,
        estimatedRevenue: 1000m, estimatedCost: 600m, branchId: 1, assignedEmployeeId: 10,
        expectedDepartureDate: Now.AddDays(1), expectedArrivalDate: Now.AddDays(10), utcNow: Now);

    [Fact]
    public void Create_sets_draft_status_timestamps_and_profit()
    {
        var shipment = NewShipment();

        shipment.Status.Should().Be(ShipmentStatus.Draft);
        shipment.CreatedAt.Should().Be(Now);
        shipment.UpdatedAt.Should().Be(Now);
        shipment.EstimatedProfit.Should().Be(400m);
    }

    [Fact]
    public void Create_rejects_arrival_before_departure() =>
        FluentActions.Invoking(() => Shipment.Create(
                "N", "c", "o", "d", ShipmentMode.Air, 1, 1, 1, 1,
                Now.AddDays(10), Now.AddDays(1), Now))
            .Should().Throw<ArgumentException>();

    [Fact]
    public void Create_rejects_negative_amounts() =>
        FluentActions.Invoking(() => Shipment.Create(
                "N", "c", "o", "d", ShipmentMode.Air, -1, 0, 1, 1,
                Now.AddDays(1), Now.AddDays(2), Now))
            .Should().Throw<ArgumentOutOfRangeException>();

    [Fact]
    public void ChangeStatus_valid_transition_updates_status_and_appends_history()
    {
        var shipment = NewShipment();

        shipment.ChangeStatus(ShipmentStatus.Booked, changedByEmployeeId: 10, remarks: "ok", utcNow: Now.AddHours(1));

        shipment.Status.Should().Be(ShipmentStatus.Booked);
        shipment.UpdatedAt.Should().Be(Now.AddHours(1));
        shipment.StatusHistory.Should().ContainSingle();
        var entry = shipment.StatusHistory.Single();
        entry.PreviousStatus.Should().Be(ShipmentStatus.Draft);
        entry.NewStatus.Should().Be(ShipmentStatus.Booked);
        entry.ChangedByEmployeeId.Should().Be(10);
        entry.Remarks.Should().Be("ok");
    }

    [Fact]
    public void ChangeStatus_invalid_transition_throws_and_leaves_state_unchanged()
    {
        var shipment = NewShipment();

        FluentActions.Invoking(() =>
                shipment.ChangeStatus(ShipmentStatus.Delivered, 10, null, Now))
            .Should().Throw<InvalidStatusTransitionException>();

        shipment.Status.Should().Be(ShipmentStatus.Draft);
        shipment.StatusHistory.Should().BeEmpty();
    }

    [Fact]
    public void IsDelayed_true_when_arrival_passed_and_still_active()
    {
        var shipment = Shipment.Create(
            "SHP-D", "c", "o", "d", ShipmentMode.Rail, 1, 1, 1, 1,
            Now.AddDays(-10), Now.AddDays(-2), Now);

        shipment.IsDelayed(Now).Should().BeTrue();
    }

    [Fact]
    public void IsDelayed_false_when_delivered_even_if_arrival_passed()
    {
        var shipment = Shipment.Create(
            "SHP-D2", "c", "o", "d", ShipmentMode.Rail, 1, 1, 1, 1,
            Now.AddDays(-10), Now.AddDays(-2), Now);
        shipment.ChangeStatus(ShipmentStatus.Booked, 1, null, Now);
        shipment.ChangeStatus(ShipmentStatus.InTransit, 1, null, Now);
        shipment.ChangeStatus(ShipmentStatus.CustomsClearance, 1, null, Now);
        shipment.ChangeStatus(ShipmentStatus.Delivered, 1, null, Now);

        shipment.IsDelayed(Now).Should().BeFalse();
    }
}
