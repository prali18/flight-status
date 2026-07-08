using FlightStatus.Api.Providers;

namespace FlightStatus.Tests.Providers;

public class AeroTrackProviderTests
{
    private readonly AeroTrackProvider _provider = new();

    [Fact]
    public async Task GetFlightStatusAsync_OnTimeFlight_ReturnsFullData()
    {
        var result = await _provider.GetFlightStatusAsync("SR100", new DateOnly(2026, 7, 8));

        Assert.NotNull(result);
        Assert.Equal("ON_SCHEDULE", result.ProviderStatus);
        Assert.Equal("T1", result.Terminal);
    }

    [Fact]
    public async Task GetFlightStatusAsync_DelayedFlight_ReturnsDelayReason()
    {
        var result = await _provider.GetFlightStatusAsync("SR200", new DateOnly(2026, 7, 8));

        Assert.NotNull(result);
        Assert.Equal("LATE", result.ProviderStatus);
        Assert.NotNull(result.DelayReason);
    }

    [Fact]
    public async Task GetFlightStatusAsync_CancelledFlight_ReturnsNoActualTimes()
    {
        var result = await _provider.GetFlightStatusAsync("SR300", new DateOnly(2026, 7, 8));

        Assert.NotNull(result);
        Assert.Equal("CANCELLED", result.ProviderStatus);
        Assert.Null(result.ActualDeparture);
    }

    [Fact]
    public async Task GetFlightStatusAsync_DivertedFlight_ReturnsRerouted()
    {
        var result = await _provider.GetFlightStatusAsync("SR400", new DateOnly(2026, 7, 8));

        Assert.NotNull(result);
        Assert.Equal("REROUTED", result.ProviderStatus);
        Assert.Equal("T3", result.Terminal);
    }

    [Fact]
    public async Task GetFlightStatusAsync_UnknownFlight_ReturnsNull()
    {
        var result = await _provider.GetFlightStatusAsync("SR999", new DateOnly(2026, 7, 8));

        Assert.Null(result);
    }

    [Fact]
    public async Task GetFlightStatusAsync_CaseInsensitive_ReturnsData()
    {
        var result = await _provider.GetFlightStatusAsync("sr100", new DateOnly(2026, 7, 8));

        Assert.NotNull(result);
        Assert.Equal("ON_SCHEDULE", result.ProviderStatus);
    }
}
