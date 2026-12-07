using Microsoft.EntityFrameworkCore;
using SatelliteScheduler.Api.Data;
using SatelliteScheduler.Api.Dtos;
using SatelliteScheduler.Api.Models;
using SatelliteScheduler.Api.Services.Interfaces;

namespace SatelliteScheduler.Api.Services;

public class DuplicateNoradIdException(int noradId) 
    : Exception($"A satellite with NORAD ID {noradId} already exists.");

public class SatelliteService(AppDbContext db) : ISatelliteService
{
    public async Task<IReadOnlyList<SatelliteResponse>> GetAllAsync() =>
        await db.Satellites
            .OrderBy(s => s.Name)
            .Select(s => ToResponse(s))
            .ToListAsync();
    
    public async Task<SatelliteResponse?> GetByIdAsync(int id)
    {
        var satellite = await db.Satellites.FindAsync(id);
        return satellite is null ? null : ToResponse(satellite);
    }

    public async Task<SatelliteResponse> CreateAsync(CreateSatelliteRequest request)
    {
        if (await db.Satellites.AnyAsync(s => s.NoradId == request.NoradId))
            throw new DuplicateNoradIdException(request.NoradId);
        
        var satellite = new Satellite
        {
            Name = request.Name,
            NoradId = request.NoradId,
            OrbitType = request.OrbitType
        };
        db.Satellites.Add(satellite);
        await db.SaveChangesAsync();
        return ToResponse(satellite);
    }

    public async Task<SatelliteResponse?> UpdateAsync(int id, UpdateSatelliteRequest request)
    {
        var satellite = await db.Satellites.FindAsync(id);
        if (satellite is null) return null;

        satellite.Name = request.Name;
        satellite.OrbitType = request.OrbitType;
        satellite.Status = request.Status;

        await db.SaveChangesAsync();
        return ToResponse(satellite);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var satellite = await db.Satellites.FindAsync(id);
        if (satellite is null) return false;

        db.Satellites.Remove(satellite);
        await db.SaveChangesAsync();
        return true;
    }

    private static SatelliteResponse ToResponse(Satellite s) =>
        new(s.Id, s.Name, s.NoradId, s.OrbitType, s.Status, s.CreatedAt);
}
