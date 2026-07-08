using FlightStatus.Api.Models;

namespace FlightStatus.Tests.Models;

public class FlightStatusResultTests
{
    [Fact]
    public void FlightStatusResult_CanBeConstructedWithAllFields()
    {
        var result = new FlightStatusResult(
            FlightNumber: "SR100",
            Date: "2026-07-08",
            Status: UnifiedFlightStatus.OnTime,
            ScheduledDeparture: new DateTime(2026, 7, 8, 10, 0, 0, DateTimeKind.Utc),
            ActualDeparture: new DateTime(2026, 7, 8, 10, 5, 0, DateTimeKind.Utc),
            ScheduledArrival: new DateTime(2026, 7, 8, 13, 0, 0, DateTimeKind.Utc),
            ActualArrival: new DateTime(2026, 7, 8, 13, 2, 0, DateTimeKind.Utc),
            Terminal: "T1",
            Gate: "A5",
            DelayReason: null,
            LastUpdatedUtc: new DateTime(2026, 7, 8, 9, 30, 0, DateTimeKind.Utc),
            Message: null
        );

        Assert.Equal("SR100", result.FlightNumber);
        Assert.Equal(UnifiedFlightStatus.OnTime, result.Status);
        Assert.Equal("T1", result.Terminal);
    }

    [Fact]
    public void FlightStatusResult_CanBeConstructedWithNullableFields()
    {
        var result = new FlightStatusResult(
            FlightNumber: "SR500",
            Date: "2026-07-08",
            Status: UnifiedFlightStatus.Unknown,
            ScheduledDeparture: null,
            ActualDeparture: null,
            ScheduledArrival: null,
            ActualArrival: null,
            Terminal: null,
            Gate: null,
            DelayReason: null,
            LastUpdatedUtc: null,
            Message: "No data available"
        );

        Assert.Equal(UnifiedFlightStatus.Unknown, result.Status);
        Assert.Null(result.Terminal);
        Assert.Equal("No data available", result.Message);
    }
}
