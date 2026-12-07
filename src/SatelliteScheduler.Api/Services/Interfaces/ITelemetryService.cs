using SatelliteScheduler.Api.Dtos;

namespace SatelliteScheduler.Api.Services.Interfaces;

public interface ITelemetryService
{
    Task<IReadOnlyList<TelemetryResponse>> GetRecentAsync(int satelliteId, int limit);
    Task<TelemetryResponse?> GetByIdAsync(int satelliteId, long id);
    Task<TelemetryResponse?> GetLatestAsync(int satelliteId);
    Task<TelemetryResponse?> AddAsync(int satelliteId, CreateTelemetryRequest request);
}