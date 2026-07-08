using FlightStatus.Api.Providers;

namespace FlightStatus.Tests.Providers;

public class QuickFlightProviderTests
{
    private readonly QuickFlightProvider _provider = new();

    [Fact]
    public async Task GetFlightStatusAsync_OnTimeFlight_ReturnsMinimalData()
    {
        var result = await _provider.GetFlightStatusAsync("SR100", new DateOnly(2026, 7, 8));

        Assert.NotNull(result);
        Assert.Equal("Punctual", result.ProviderStatus);
        Assert.Null(result.Terminal);
    }

    [Fact]
    public async Task GetFlightStatusAsync_DelayedFlight_ReturnsNoGateOrTerminal()
    {
        var result = await _provider.GetFlightStatusAsync("SR200", new DateOnly(2026, 7, 8));

        Assert.NotNull(result);
        Assert.Equal("Behind Schedule", result.ProviderStatus);
        Assert.Null(result.Gate);
    }

    [Fact]
    public async Task GetFlightStatusAsync_CancelledFlight_ReturnsNotOperating()
    {
        var result = await _provider.GetFlightStatusAsync("SR300", new DateOnly(2026, 7, 8));

        Assert.NotNull(result);
        Assert.Equal("Not Operating", result.ProviderStatus);
    }

    [Fact]
    public async Task GetFlightStatusAsync_DivertedFlight_ReturnsAlternateLanding()
    {
        var result = await _provider.GetFlightStatusAsync("SR400", new DateOnly(2026, 7, 8));

        Assert.NotNull(result);
        Assert.Equal("Alternate Landing", result.ProviderStatus);
    }

    [Fact]
    public async Task GetFlightStatusAsync_UnknownFlight_ReturnsNull()
    {
        var result = await _provider.GetFlightStatusAsync("SR500", new DateOnly(2026, 7, 8));

        Assert.Null(result);
    }

    [Fact]
    public async Task GetFlightStatusAsync_HasScheduledTimesOnly()
    {
        var result = await _provider.GetFlightStatusAsync("SR100", new DateOnly(2026, 7, 8));

        Assert.NotNull(result);
        Assert.NotNull(result.ScheduledDeparture);
        Assert.Null(result.ActualDeparture);
    }
}
