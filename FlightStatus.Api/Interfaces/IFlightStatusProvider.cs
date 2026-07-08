using FlightStatus.Api.Models;

namespace FlightStatus.Api.Interfaces;

public interface IFlightStatusProvider
{
    string ProviderName { get; }
    Task<ProviderFlightData?> GetFlightStatusAsync(string flightNumber, DateOnly date);
}
