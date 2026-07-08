using FlightStatus.Api.Models;
using FlightStatus.Api.Services;

namespace FlightStatus.Tests.Services;

public class FlightStatusMergerTests
{
    private readonly FlightStatusMerger _merger = new(new FlightStatusNormaliser());

    [Fact]
    public void Merge_BothProvidersRespond_PrefersLaterTimestamp()
    {
        var olderData = new ProviderFlightData(
            "SR100", "ON_SCHEDULE",
            new DateTime(2026, 7, 8, 10, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 7, 8, 10, 5, 0, DateTimeKind.Utc),
            null, null,
            new DateTime(2026, 7, 8, 9, 0, 0, DateTimeKind.Utc),
            "T1", "A5", null);
        var newerData = new ProviderFlightData(
            "SR100", "Punctual",
            new DateTime(2026, 7, 8, 10, 0, 0, DateTimeKind.Utc),
            null, null, null,
            new DateTime(2026, 7, 8, 9, 30, 0, DateTimeKind.Utc));

        var result = _merger.Merge("SR100", new DateOnly(2026, 7, 8), olderData, newerData);

        Assert.Equal(new DateTime(2026, 7, 8, 9, 30, 0, DateTimeKind.Utc), result.LastUpdatedUtc);
    }

    [Fact]
    public void Merge_NeitherProviderResponds_ReturnsUnknownWithMessage()
    {
        var result = _merger.Merge("SR999", new DateOnly(2026, 7, 8), null, null);

        Assert.Equal(UnifiedFlightStatus.Unknown, result.Status);
        Assert.NotNull(result.Message);
    }

    [Fact]
    public void Merge_OnlyFirstProviderResponds_UsesAvailableData()
    {
        var data = new ProviderFlightData(
            "SR300", "CANCELLED",
            new DateTime(2026, 7, 8, 8, 0, 0, DateTimeKind.Utc),
            null, null, null,
            new DateTime(2026, 7, 8, 6, 0, 0, DateTimeKind.Utc),
            "T1", null, "Severe weather");

        var result = _merger.Merge("SR300", new DateOnly(2026, 7, 8), data, null);

        Assert.Equal(UnifiedFlightStatus.Cancelled, result.Status);
        Assert.Equal("T1", result.Terminal);
    }

    [Fact]
    public void Merge_OnlySecondProviderResponds_UsesAvailableData()
    {
        var data = new ProviderFlightData(
            "SR200", "Behind Schedule",
            new DateTime(2026, 7, 8, 14, 0, 0, DateTimeKind.Utc),
            null, null, null,
            new DateTime(2026, 7, 8, 14, 5, 0, DateTimeKind.Utc));

        var result = _merger.Merge("SR200", new DateOnly(2026, 7, 8), null, data);

        Assert.Equal(UnifiedFlightStatus.Delayed, result.Status);
    }

    [Fact]
    public void Merge_PreservesFlightNumberAndDate()
    {
        var data = new ProviderFlightData(
            "SR100", "Punctual",
            new DateTime(2026, 7, 8, 10, 0, 0, DateTimeKind.Utc),
            null, null, null,
            DateTime.UtcNow);

        var result = _merger.Merge("SR100", new DateOnly(2026, 7, 8), null, data);

        Assert.Equal("SR100", result.FlightNumber);
        Assert.Equal("2026-07-08", result.Date);
    }

    [Fact]
    public void Merge_BothSameTimestamp_PrefersFirst()
    {
        var timestamp = new DateTime(2026, 7, 8, 9, 0, 0, DateTimeKind.Utc);
        var first = new ProviderFlightData("SR100", "ON_SCHEDULE",
            new DateTime(2026, 7, 8, 10, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 7, 8, 10, 5, 0, DateTimeKind.Utc),
            null, null, timestamp, "T1", "A5", null);
        var second = new ProviderFlightData("SR100", "Punctual",
            new DateTime(2026, 7, 8, 10, 0, 0, DateTimeKind.Utc),
            null, null, null, timestamp);

        var result = _merger.Merge("SR100", new DateOnly(2026, 7, 8), first, second);

        Assert.Equal("T1", result.Terminal);
    }
}
