namespace FlightStatus.Api.Models;

public record FlightStatusResult(
    string FlightNumber,
    string Date,
    UnifiedFlightStatus Status,
    DateTime? ScheduledDeparture,
    DateTime? ActualDeparture,
    DateTime? ScheduledArrival,
    DateTime? ActualArrival,
    string? Terminal,
    string? Gate,
    string? DelayReason,
    DateTime? LastUpdatedUtc,
    string? Message
);
