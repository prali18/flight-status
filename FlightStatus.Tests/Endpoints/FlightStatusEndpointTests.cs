using System.Net;
using System.Net.Http.Json;
using FlightStatus.Api.Models;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FlightStatus.Tests.Endpoints;

public class FlightStatusEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public FlightStatusEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetFlightStatus_MissingFlightNumber_Returns400()
    {
        var response = await _client.GetAsync("/flights/status?date=2026-07-08");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetFlightStatus_MissingDate_Returns400()
    {
        var response = await _client.GetAsync("/flights/status?flightNumber=SR100");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetFlightStatus_InvalidDateFormat_Returns400()
    {
        var response = await _client.GetAsync("/flights/status?flightNumber=SR100&date=08-07-2026");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetFlightStatus_ValidOnTimeFlight_Returns200()
    {
        var response = await _client.GetAsync("/flights/status?flightNumber=SR100&date=2026-07-08");
        var content = await response.Content.ReadFromJsonAsync<FlightStatusResult>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("SR100", content?.FlightNumber);
        Assert.Equal(UnifiedFlightStatus.OnTime, content?.Status);
    }

    [Fact]
    public async Task GetFlightStatus_DelayedFlight_ReturnsDelayed()
    {
        var response = await _client.GetAsync("/flights/status?flightNumber=SR200&date=2026-07-08");
        var content = await response.Content.ReadFromJsonAsync<FlightStatusResult>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(UnifiedFlightStatus.Delayed, content?.Status);
    }

    [Fact]
    public async Task GetFlightStatus_CancelledFlight_ReturnsCancelled()
    {
        var response = await _client.GetAsync("/flights/status?flightNumber=SR300&date=2026-07-08");
        var content = await response.Content.ReadFromJsonAsync<FlightStatusResult>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(UnifiedFlightStatus.Cancelled, content?.Status);
    }

    [Fact]
    public async Task GetFlightStatus_DivertedFlight_ReturnsDiverted()
    {
        var response = await _client.GetAsync("/flights/status?flightNumber=SR400&date=2026-07-08");
        var content = await response.Content.ReadFromJsonAsync<FlightStatusResult>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(UnifiedFlightStatus.Diverted, content?.Status);
    }

    [Fact]
    public async Task GetFlightStatus_UnknownFlight_ReturnsUnknown()
    {
        var response = await _client.GetAsync("/flights/status?flightNumber=SR500&date=2026-07-08");
        var content = await response.Content.ReadFromJsonAsync<FlightStatusResult>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(UnifiedFlightStatus.Unknown, content?.Status);
        Assert.NotNull(content?.Message);
    }

    [Fact]
    public async Task GetFlightStatus_BothParamsMissing_Returns400()
    {
        var response = await _client.GetAsync("/flights/status");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
