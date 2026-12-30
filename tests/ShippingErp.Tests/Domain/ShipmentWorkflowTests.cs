using FluentAssertions;
using ShippingErp.Domain.Shipments;
using Xunit;

namespace ShippingErp.Tests.Domain;

public class ShipmentWorkflowTests
{
    [Theory]
    [InlineData(ShipmentStatus.Draft, ShipmentStatus.Booked)]
    [InlineData(ShipmentStatus.Booked, ShipmentStatus.InTransit)]
    [InlineData(ShipmentStatus.InTransit, ShipmentStatus.CustomsClearance)]
    [InlineData(ShipmentStatus.CustomsClearance, ShipmentStatus.Delivered)]
    [InlineData(ShipmentStatus.Delivered, ShipmentStatus.Closed)]
    [InlineData(ShipmentStatus.Draft, ShipmentStatus.Cancelled)]
    [InlineData(ShipmentStatus.CustomsClearance, ShipmentStatus.Cancelled)]
    public void CanTransition_allows_valid_moves(ShipmentStatus from, ShipmentStatus to) =>
        ShipmentWorkflow.CanTransition(from, to).Should().BeTrue();

    [Theory]
    [InlineData(ShipmentStatus.Draft, ShipmentStatus.Delivered)]   // skipping stages
    [InlineData(ShipmentStatus.Booked, ShipmentStatus.Draft)]      // moving backwards
    [InlineData(ShipmentStatus.Delivered, ShipmentStatus.Cancelled)] // cannot cancel after delivery
    [InlineData(ShipmentStatus.Closed, ShipmentStatus.InTransit)]  // terminal
    [InlineData(ShipmentStatus.Cancelled, ShipmentStatus.Booked)]  // terminal
    [InlineData(ShipmentStatus.InTransit, ShipmentStatus.InTransit)] // same status
    public void CanTransition_rejects_invalid_moves(ShipmentStatus from, ShipmentStatus to) =>
        ShipmentWorkflow.CanTransition(from, to).Should().BeFalse();

    [Fact]
    public void Terminal_statuses_have_no_allowed_transitions()
    {
        ShipmentWorkflow.AllowedTransitions(ShipmentStatus.Closed).Should().BeEmpty();
        ShipmentWorkflow.AllowedTransitions(ShipmentStatus.Cancelled).Should().BeEmpty();
    }
}
