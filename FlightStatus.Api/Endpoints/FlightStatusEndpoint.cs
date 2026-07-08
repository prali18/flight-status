using FlightStatus.Api.Interfaces;
using FlightStatus.Api.Models;
using FlightStatus.Api.Services;

namespace FlightStatus.Api.Endpoints;

public static class FlightStatusEndpoint
{
    public static void MapFlightStatusEndpoints(this WebApplication app)
    {
        app.MapGet("/flights/status", async (
            string? flightNumber,
            string? date,
            IEnumerable<IFlightStatusProvider> providers,
            FlightStatusMerger merger) =>
        {
            if (string.IsNullOrWhiteSpace(flightNumber))
            {
                return Results.BadRequest(new { error = "flightNumber is required." });
            }

            if (string.IsNullOrWhiteSpace(date))
            {
                return Results.BadRequest(new { error = "date is required." });
            }

            if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", out var parsedDate))
            {
                return Results.BadRequest(new { error = "date must be in yyyy-MM-dd format." });
            }

            var providerResults = await QueryAllProviders(providers, flightNumber, parsedDate);

            var aeroTrackData = providerResults.GetValueOrDefault("AeroTrack");
            var quickFlightData = providerResults.GetValueOrDefault("QuickFlight");

            var mergedResult = merger.Merge(flightNumber, parsedDate, aeroTrackData, quickFlightData);

            return Results.Ok(mergedResult);
        });
    }

    private static async Task<Dictionary<string, ProviderFlightData?>> QueryAllProviders(
        IEnumerable<IFlightStatusProvider> providers,
        string flightNumber,
        DateOnly date)
    {
        var tasks = providers.Select(async p => new
        {
            p.ProviderName,
            Data = await p.GetFlightStatusAsync(flightNumber, date)
        });

        var results = await Task.WhenAll(tasks);
        return results.ToDictionary(r => r.ProviderName, r => r.Data);
    }
}
