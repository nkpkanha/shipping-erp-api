using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using ShippingErp.Application.Shipments.Dtos;
using Xunit;

namespace ShippingErp.Tests.Api;

public class ShipmentsApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _client;

    public ShipmentsApiTests(CustomWebApplicationFactory factory) => _client = factory.CreateClient();

    private static object ValidCreateBody() => new
    {
        customerName = "Acme Imports",
        origin = "Shanghai",
        destination = "Rotterdam",
        mode = "Sea",
        estimatedRevenue = 42000,
        estimatedCost = 31000,
        branchId = 1,
        assignedEmployeeId = 101,
        expectedDepartureDate = "2026-02-01",
        expectedArrivalDate = "2026-03-05"
    };

    [Fact]
    public async Task Create_then_get_returns_created_shipment()
    {
        var create = await _client.PostAsJsonAsync("/api/shipments", ValidCreateBody());
        create.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await create.Content.ReadFromJsonAsync<ShipmentResponse>(Json);
        created.Should().NotBeNull();
        created!.Status.Should().Be("Draft");
        created.EstimatedProfit.Should().Be(11000m);

        var get = await _client.GetAsync($"/api/shipments/{created.Id}");
        get.StatusCode.Should().Be(HttpStatusCode.OK);
        var fetched = await get.Content.ReadFromJsonAsync<ShipmentResponse>(Json);
        fetched!.ShipmentNumber.Should().Be(created.ShipmentNumber);
    }

    [Fact]
    public async Task Create_with_invalid_dates_returns_400()
    {
        var body = new
        {
            customerName = "Bad Dates",
            origin = "A",
            destination = "B",
            mode = "Air",
            estimatedRevenue = 10,
            estimatedCost = 5,
            branchId = 1,
            assignedEmployeeId = 1,
            expectedDepartureDate = "2026-03-10",
            expectedArrivalDate = "2026-03-01"
        };

        var response = await _client.PostAsJsonAsync("/api/shipments", body);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Invalid_status_transition_returns_409()
    {
        var create = await _client.PostAsJsonAsync("/api/shipments", ValidCreateBody());
        var created = await create.Content.ReadFromJsonAsync<ShipmentResponse>(Json);

        var response = await _client.PutAsJsonAsync(
            $"/api/shipments/{created!.Id}/status",
            new { newStatus = "Delivered", changedByEmployeeId = 101 });

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Get_unknown_shipment_returns_404()
    {
        var response = await _client.GetAsync("/api/shipments/987654");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Summary_endpoint_returns_ok()
    {
        var response = await _client.GetAsync("/api/shipments/summary");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
