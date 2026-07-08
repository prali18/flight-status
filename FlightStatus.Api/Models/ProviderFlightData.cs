namespace FlightStatus.Api.Models;

public record ProviderFlightData(
    string FlightNumber,
    string ProviderStatus,
    DateTime? ScheduledDeparture,
    DateTime? ActualDeparture,
    DateTime? ScheduledArrival,
    DateTime? ActualArrival,
    DateTime LastUpdatedUtc,
    string? Terminal = null,
    string? Gate = null,
    string? DelayReason = null
);
