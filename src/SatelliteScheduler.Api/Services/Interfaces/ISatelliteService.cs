using SatelliteScheduler.Api.Dtos;

namespace SatelliteScheduler.Api.Services.Interfaces;

public interface ISatelliteService
{
    Task<IReadOnlyList<SatelliteResponse>> GetAllAsync();
    Task<SatelliteResponse?> GetByIdAsync(int id);
    Task<SatelliteResponse> CreateAsync(CreateSatelliteRequest request);
    Task<SatelliteResponse?> UpdateAsync(int id, UpdateSatelliteRequest request);
    Task<bool> DeleteAsync(int id);
}