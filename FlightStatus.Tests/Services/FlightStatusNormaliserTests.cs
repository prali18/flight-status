using FlightStatus.Api.Models;
using FlightStatus.Api.Services;

namespace FlightStatus.Tests.Services;

public class FlightStatusNormaliserTests
{
    private readonly FlightStatusNormaliser _normaliser = new();

    [Theory]
    [InlineData("ON_SCHEDULE", UnifiedFlightStatus.OnTime)]
    [InlineData("LATE", UnifiedFlightStatus.Delayed)]
    [InlineData("CANCELLED", UnifiedFlightStatus.Cancelled)]
    [InlineData("REROUTED", UnifiedFlightStatus.Diverted)]
    public void Normalise_AeroTrackVocabulary_MapsCorrectly(string providerStatus, UnifiedFlightStatus expected)
    {
        var data = CreateProviderData(providerStatus);

        var result = _normaliser.Normalise(data);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("Punctual", UnifiedFlightStatus.OnTime)]
    [InlineData("Behind Schedule", UnifiedFlightStatus.Delayed)]
    [InlineData("Not Operating", UnifiedFlightStatus.Cancelled)]
    [InlineData("Alternate Landing", UnifiedFlightStatus.Diverted)]
    public void Normalise_QuickFlightVocabulary_MapsCorrectly(string providerStatus, UnifiedFlightStatus expected)
    {
        var data = CreateProviderData(providerStatus);

        var result = _normaliser.Normalise(data);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Normalise_UnrecognisedStatus_ReturnsUnknown()
    {
        var data = CreateProviderData("SOMETHING_UNEXPECTED");

        var result = _normaliser.Normalise(data);

        Assert.Equal(UnifiedFlightStatus.Unknown, result);
    }

    [Fact]
    public void Normalise_ActualWithin15MinOfSchedule_ReturnsOnTime()
    {
        var scheduled = new DateTime(2026, 7, 8, 10, 0, 0, DateTimeKind.Utc);
        var data = new ProviderFlightData(
            FlightNumber: "SR100",
            ProviderStatus: "ON_SCHEDULE",
            ScheduledDeparture: scheduled,
            ActualDeparture: scheduled.AddMinutes(10),
            ScheduledArrival: null,
            ActualArrival: null,
            LastUpdatedUtc: DateTime.UtcNow
        );

        var result = _normaliser.Normalise(data);

        Assert.Equal(UnifiedFlightStatus.OnTime, result);
    }

    [Fact]
    public void Normalise_ActualBeyond15MinOfSchedule_ReturnsDelayed()
    {
        var scheduled = new DateTime(2026, 7, 8, 10, 0, 0, DateTimeKind.Utc);
        var data = new ProviderFlightData(
            FlightNumber: "SR200",
            ProviderStatus: "LATE",
            ScheduledDeparture: scheduled,
            ActualDeparture: scheduled.AddMinutes(25),
            ScheduledArrival: null,
            ActualArrival: null,
            LastUpdatedUtc: DateTime.UtcNow
        );

        var result = _normaliser.Normalise(data);

        Assert.Equal(UnifiedFlightStatus.Delayed, result);
    }

    [Fact]
    public void Normalise_CancelledStatus_IgnoresTimeCheck()
    {
        var data = new ProviderFlightData(
            FlightNumber: "SR300",
            ProviderStatus: "CANCELLED",
            ScheduledDeparture: new DateTime(2026, 7, 8, 10, 0, 0, DateTimeKind.Utc),
            ActualDeparture: null,
            ScheduledArrival: null,
            ActualArrival: null,
            LastUpdatedUtc: DateTime.UtcNow
        );

        var result = _normaliser.Normalise(data);

        Assert.Equal(UnifiedFlightStatus.Cancelled, result);
    }

    [Fact]
    public void Normalise_ArrivalBased_Within15Min_ReturnsOnTime()
    {
        var scheduled = new DateTime(2026, 7, 8, 13, 0, 0, DateTimeKind.Utc);
        var data = new ProviderFlightData(
            FlightNumber: "SR100",
            ProviderStatus: "ON_SCHEDULE",
            ScheduledDeparture: null,
            ActualDeparture: null,
            ScheduledArrival: scheduled,
            ActualArrival: scheduled.AddMinutes(5),
            LastUpdatedUtc: DateTime.UtcNow
        );

        var result = _normaliser.Normalise(data);

        Assert.Equal(UnifiedFlightStatus.OnTime, result);
    }

    private static ProviderFlightData CreateProviderData(string providerStatus)
    {
        return new ProviderFlightData(
            FlightNumber: "TEST",
            ProviderStatus: providerStatus,
            ScheduledDeparture: null,
            ActualDeparture: null,
            ScheduledArrival: null,
            ActualArrival: null,
            LastUpdatedUtc: DateTime.UtcNow
        );
    }
}
