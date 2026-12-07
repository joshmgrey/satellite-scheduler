using SatelliteScheduler.Api.Dtos;

namespace SatelliteScheduler.Api.Services.Interfaces;

public interface IGroundStationService
{
    Task<IReadOnlyList<GroundStationResponse>> GetAllAsync();
    Task<GroundStationResponse?> GetByIdAsync(int id);
    Task<GroundStationResponse> CreateAsync(CreateGroundStationRequest request);
    Task<GroundStationResponse?> UpdateAsync(int id, UpdateGroundStationRequest request);
    Task<bool> DeleteAsync(int id);
}