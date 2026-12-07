using Microsoft.EntityFrameworkCore;
using SatelliteScheduler.Api.Data;
using SatelliteScheduler.Api.Dtos;
using SatelliteScheduler.Api.Models;
using SatelliteScheduler.Api.Services.Interfaces;

namespace SatelliteScheduler.Api.Services;

public class DuplicateGroundStationNameException(string name) 
    : Exception($"A ground station with name '{name}' already exists.");

public class GroundStationService(AppDbContext db) : IGroundStationService
{
    public async Task<IReadOnlyList<GroundStationResponse>> GetAllAsync() =>
        await db.GroundStations
            .OrderBy(g => g.Name)
            .Select(g => ToResponse(g))
            .ToListAsync();
    
    public async Task<GroundStationResponse?> GetByIdAsync(int id)
    {
        var groundStation = await db.GroundStations.FindAsync(id);
        return groundStation is null ? null : ToResponse(groundStation);
    }

    public async Task<GroundStationResponse> CreateAsync(CreateGroundStationRequest request)
    {
        if (await db.GroundStations.AnyAsync(g => g.Name == request.Name))
            throw new DuplicateGroundStationNameException(request.Name);
        
        var groundStation = new GroundStation
        {
            Name = request.Name,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            AntennaBand = request.AntennaBand
        };
        db.GroundStations.Add(groundStation);
        await db.SaveChangesAsync();
        return ToResponse(groundStation);
    }

    public async Task<GroundStationResponse?> UpdateAsync(int id, UpdateGroundStationRequest request)
    {
        var groundStation = await db.GroundStations.FindAsync(id);
        if (groundStation is null) return null;
        
        if (groundStation.Name != request.Name && await db.GroundStations.AnyAsync(g => g.Name == request.Name))
            throw new DuplicateGroundStationNameException(request.Name);

        groundStation.Name = request.Name;
        groundStation.Latitude = request.Latitude;
        groundStation.Longitude = request.Longitude;
        groundStation.AntennaBand = request.AntennaBand;
        groundStation.IsActive = request.IsActive;

        await db.SaveChangesAsync();
        return ToResponse(groundStation);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var groundStation = await db.GroundStations.FindAsync(id);
        if (groundStation is null) return false;

        db.GroundStations.Remove(groundStation);
        await db.SaveChangesAsync();
        return true;
    }

    private static GroundStationResponse ToResponse(GroundStation g) =>
        new(g.Id, g.Name, g.Latitude, g.Longitude, g.AntennaBand, g.IsActive, g.CreatedAt);
}