using FlightStatus.Api.Interfaces;
using FlightStatus.Api.Models;

namespace FlightStatus.Api.Providers;

public class QuickFlightProvider : IFlightStatusProvider
{
    public string ProviderName => "QuickFlight";

    private static readonly Dictionary<string, ProviderFlightData> FlightDatabase = new()
    {
        ["SR100"] = new ProviderFlightData(
            FlightNumber: "SR100",
            ProviderStatus: "Punctual",
            ScheduledDeparture: new DateTime(2026, 7, 8, 10, 0, 0, DateTimeKind.Utc),
            ActualDeparture: null,
            ScheduledArrival: new DateTime(2026, 7, 8, 13, 0, 0, DateTimeKind.Utc),
            ActualArrival: null,
            LastUpdatedUtc: new DateTime(2026, 7, 8, 9, 25, 0, DateTimeKind.Utc)
        ),
        ["SR200"] = new ProviderFlightData(
            FlightNumber: "SR200",
            ProviderStatus: "Behind Schedule",
            ScheduledDeparture: new DateTime(2026, 7, 8, 14, 0, 0, DateTimeKind.Utc),
            ActualDeparture: null,
            ScheduledArrival: new DateTime(2026, 7, 8, 17, 0, 0, DateTimeKind.Utc),
            ActualArrival: null,
            LastUpdatedUtc: new DateTime(2026, 7, 8, 14, 5, 0, DateTimeKind.Utc)
        ),
        ["SR300"] = new ProviderFlightData(
            FlightNumber: "SR300",
            ProviderStatus: "Not Operating",
            ScheduledDeparture: new DateTime(2026, 7, 8, 8, 0, 0, DateTimeKind.Utc),
            ActualDeparture: null,
            ScheduledArrival: new DateTime(2026, 7, 8, 11, 0, 0, DateTimeKind.Utc),
            ActualArrival: null,
            LastUpdatedUtc: new DateTime(2026, 7, 8, 5, 50, 0, DateTimeKind.Utc)
        ),
        ["SR400"] = new ProviderFlightData(
            FlightNumber: "SR400",
            ProviderStatus: "Alternate Landing",
            ScheduledDeparture: new DateTime(2026, 7, 8, 16, 0, 0, DateTimeKind.Utc),
            ActualDeparture: null,
            ScheduledArrival: new DateTime(2026, 7, 8, 19, 0, 0, DateTimeKind.Utc),
            ActualArrival: null,
            LastUpdatedUtc: new DateTime(2026, 7, 8, 17, 55, 0, DateTimeKind.Utc)
        )
    };

    public Task<ProviderFlightData?> GetFlightStatusAsync(string flightNumber, DateOnly date)
    {
        FlightDatabase.TryGetValue(flightNumber.ToUpperInvariant(), out var result);
        return Task.FromResult(result);
    }
}
