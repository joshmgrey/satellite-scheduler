using SatelliteScheduler.Api.Dtos;

namespace SatelliteScheduler.Api.Services.Interfaces;

public interface IPassService
{
    Task<IReadOnlyList<PassResponse>> GetAllAsync(int? groundStationId = null, int? satelliteId = null);
    Task<PassResponse?> GetByIdAsync(int id);
    Task<PassResponse> CreateAsync(CreatePassRequest request);
    Task<PassResponse?> CancelAsync(int id);
}