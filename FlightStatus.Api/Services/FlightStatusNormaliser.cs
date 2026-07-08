using FlightStatus.Api.Models;

namespace FlightStatus.Api.Services;

public class FlightStatusNormaliser
{
    private const int DelayThresholdMinutes = 15;

    private static readonly Dictionary<string, UnifiedFlightStatus> AeroTrackStatusMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ON_SCHEDULE"] = UnifiedFlightStatus.OnTime,
        ["LATE"] = UnifiedFlightStatus.Delayed,
        ["CANCELLED"] = UnifiedFlightStatus.Cancelled,
        ["REROUTED"] = UnifiedFlightStatus.Diverted
    };

    private static readonly Dictionary<string, UnifiedFlightStatus> QuickFlightStatusMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Punctual"] = UnifiedFlightStatus.OnTime,
        ["Behind Schedule"] = UnifiedFlightStatus.Delayed,
        ["Not Operating"] = UnifiedFlightStatus.Cancelled,
        ["Alternate Landing"] = UnifiedFlightStatus.Diverted
    };

    public UnifiedFlightStatus Normalise(ProviderFlightData data)
    {
        var statusFromVocabulary = MapFromVocabulary(data.ProviderStatus);

        if (statusFromVocabulary is UnifiedFlightStatus.Cancelled or UnifiedFlightStatus.Diverted)
        {
            return statusFromVocabulary;
        }

        var timeBasedStatus = DetermineFromTimes(data);
        if (timeBasedStatus.HasValue)
        {
            return timeBasedStatus.Value;
        }

        return statusFromVocabulary;
    }

    private static UnifiedFlightStatus MapFromVocabulary(string providerStatus)
    {
        if (AeroTrackStatusMap.TryGetValue(providerStatus, out var aeroStatus))
        {
            return aeroStatus;
        }

        if (QuickFlightStatusMap.TryGetValue(providerStatus, out var quickStatus))
        {
            return quickStatus;
        }

        return UnifiedFlightStatus.Unknown;
    }

    private static UnifiedFlightStatus? DetermineFromTimes(ProviderFlightData data)
    {
        if (data.ActualDeparture.HasValue && data.ScheduledDeparture.HasValue)
        {
            var departureDelay = (data.ActualDeparture.Value - data.ScheduledDeparture.Value).TotalMinutes;
            return departureDelay > DelayThresholdMinutes
                ? UnifiedFlightStatus.Delayed
                : UnifiedFlightStatus.OnTime;
        }

        if (data.ActualArrival.HasValue && data.ScheduledArrival.HasValue)
        {
            var arrivalDelay = (data.ActualArrival.Value - data.ScheduledArrival.Value).TotalMinutes;
            return arrivalDelay > DelayThresholdMinutes
                ? UnifiedFlightStatus.Delayed
                : UnifiedFlightStatus.OnTime;
        }

        return null;
    }
}
