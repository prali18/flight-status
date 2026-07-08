using FlightStatus.Api.Models;

namespace FlightStatus.Api.Services;

public class FlightStatusMerger
{
    private readonly FlightStatusNormaliser _normaliser;

    public FlightStatusMerger(FlightStatusNormaliser normaliser)
    {
        _normaliser = normaliser;
    }

    public FlightStatusResult Merge(
        string flightNumber,
        DateOnly date,
        ProviderFlightData? aeroTrackData,
        ProviderFlightData? quickFlightData)
    {
        if (aeroTrackData is null && quickFlightData is null)
        {
            return BuildUnknownResult(flightNumber, date);
        }

        var chosen = SelectProvider(aeroTrackData, quickFlightData);
        var status = _normaliser.Normalise(chosen);

        return new FlightStatusResult(
            FlightNumber: flightNumber,
            Date: date.ToString("yyyy-MM-dd"),
            Status: status,
            ScheduledDeparture: chosen.ScheduledDeparture,
            ActualDeparture: chosen.ActualDeparture,
            ScheduledArrival: chosen.ScheduledArrival,
            ActualArrival: chosen.ActualArrival,
            Terminal: chosen.Terminal,
            Gate: chosen.Gate,
            DelayReason: chosen.DelayReason,
            LastUpdatedUtc: chosen.LastUpdatedUtc,
            Message: null
        );
    }

    private static ProviderFlightData SelectProvider(
        ProviderFlightData? aeroTrackData,
        ProviderFlightData? quickFlightData)
    {
        if (aeroTrackData is null) return quickFlightData!;
        if (quickFlightData is null) return aeroTrackData;

        return aeroTrackData.LastUpdatedUtc >= quickFlightData.LastUpdatedUtc
            ? aeroTrackData
            : quickFlightData;
    }

    private static FlightStatusResult BuildUnknownResult(string flightNumber, DateOnly date)
    {
        return new FlightStatusResult(
            FlightNumber: flightNumber,
            Date: date.ToString("yyyy-MM-dd"),
            Status: UnifiedFlightStatus.Unknown,
            ScheduledDeparture: null,
            ActualDeparture: null,
            ScheduledArrival: null,
            ActualArrival: null,
            Terminal: null,
            Gate: null,
            DelayReason: null,
            LastUpdatedUtc: null,
            Message: "No flight status data available from any provider."
        );
    }
}
