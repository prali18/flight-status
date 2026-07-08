using FlightStatus.Api.Interfaces;
using FlightStatus.Api.Models;

namespace FlightStatus.Api.Providers;

public class AeroTrackProvider : IFlightStatusProvider
{
    public string ProviderName => "AeroTrack";

    private static readonly Dictionary<string, ProviderFlightData> FlightDatabase = new()
    {
        ["SR100"] = new ProviderFlightData(
            FlightNumber: "SR100",
            ProviderStatus: "ON_SCHEDULE",
            ScheduledDeparture: new DateTime(2026, 7, 8, 10, 0, 0, DateTimeKind.Utc),
            ActualDeparture: new DateTime(2026, 7, 8, 10, 5, 0, DateTimeKind.Utc),
            ScheduledArrival: new DateTime(2026, 7, 8, 13, 0, 0, DateTimeKind.Utc),
            ActualArrival: new DateTime(2026, 7, 8, 13, 2, 0, DateTimeKind.Utc),
            LastUpdatedUtc: new DateTime(2026, 7, 8, 9, 30, 0, DateTimeKind.Utc),
            Terminal: "T1",
            Gate: "A5",
            DelayReason: null
        ),
        ["SR200"] = new ProviderFlightData(
            FlightNumber: "SR200",
            ProviderStatus: "LATE",
            ScheduledDeparture: new DateTime(2026, 7, 8, 14, 0, 0, DateTimeKind.Utc),
            ActualDeparture: new DateTime(2026, 7, 8, 14, 45, 0, DateTimeKind.Utc),
            ScheduledArrival: new DateTime(2026, 7, 8, 17, 0, 0, DateTimeKind.Utc),
            ActualArrival: new DateTime(2026, 7, 8, 17, 50, 0, DateTimeKind.Utc),
            LastUpdatedUtc: new DateTime(2026, 7, 8, 14, 10, 0, DateTimeKind.Utc),
            Terminal: "T2",
            Gate: "B3",
            DelayReason: "Air traffic control restrictions"
        ),
        ["SR300"] = new ProviderFlightData(
            FlightNumber: "SR300",
            ProviderStatus: "CANCELLED",
            ScheduledDeparture: new DateTime(2026, 7, 8, 8, 0, 0, DateTimeKind.Utc),
            ActualDeparture: null,
            ScheduledArrival: new DateTime(2026, 7, 8, 11, 0, 0, DateTimeKind.Utc),
            ActualArrival: null,
            LastUpdatedUtc: new DateTime(2026, 7, 8, 6, 0, 0, DateTimeKind.Utc),
            Terminal: "T1",
            Gate: null,
            DelayReason: "Severe weather conditions"
        ),
        ["SR400"] = new ProviderFlightData(
            FlightNumber: "SR400",
            ProviderStatus: "REROUTED",
            ScheduledDeparture: new DateTime(2026, 7, 8, 16, 0, 0, DateTimeKind.Utc),
            ActualDeparture: new DateTime(2026, 7, 8, 16, 10, 0, DateTimeKind.Utc),
            ScheduledArrival: new DateTime(2026, 7, 8, 19, 0, 0, DateTimeKind.Utc),
            ActualArrival: new DateTime(2026, 7, 8, 19, 30, 0, DateTimeKind.Utc),
            LastUpdatedUtc: new DateTime(2026, 7, 8, 18, 0, 0, DateTimeKind.Utc),
            Terminal: "T3",
            Gate: "C7",
            DelayReason: "Diverted to alternate airport due to fog"
        )
    };

    public Task<ProviderFlightData?> GetFlightStatusAsync(string flightNumber, DateOnly date)
    {
        FlightDatabase.TryGetValue(flightNumber.ToUpperInvariant(), out var result);
        return Task.FromResult(result);
    }
}
