using Microsoft.EntityFrameworkCore;
using SatelliteScheduler.Api.Data;
using SatelliteScheduler.Api.Dtos;
using SatelliteScheduler.Api.Exceptions;
using SatelliteScheduler.Api.Models;
using SatelliteScheduler.Api.Services.Interfaces;

namespace SatelliteScheduler.Api.Services;

public class PassService(AppDbContext db) : IPassService
{
    public async Task<IReadOnlyList<PassResponse>> GetAllAsync(int? groundStationId = null, int? satelliteId = null)
    {
        var query = db.Passes
            .Include(p => p.Satellite)
            .Include(p => p.GroundStation)
            .AsQueryable();
        
        if (groundStationId is not null)
            query = query.Where(p => p.GroundStationId == groundStationId);
        if (satelliteId is not null)
            query = query.Where(p => p.SatelliteId == satelliteId);
        
        var passes = await query.OrderBy(p => p.StartTime).ToListAsync();
        return passes.Select(ToResponse).ToList();
    }

    public async Task<PassResponse?> GetByIdAsync(int id)
    {
        var pass = await db.Passes
            .Include(p => p.Satellite)
            .Include(p => p.GroundStation)
            .FirstOrDefaultAsync(p => p.Id == id);
        return pass is null ? null : ToResponse(pass);
    }

    public async Task<PassResponse> CreateAsync(CreatePassRequest request)
    {
        var satellite = await db.Satellites.FindAsync(request.SatelliteId)
            ?? throw new PassValidationException($"Satellite {request.SatelliteId} does not exist.");
        if (satellite.Status != SatelliteStatus.Active)
            throw new PassValidationException($"Satellite '{satellite.Name}' is not active.");
        
        var station = await db.GroundStations.FindAsync(request.GroundStationId)
            ?? throw new PassValidationException($"Ground station {request.GroundStationId} does not exist.");
        if (!station.IsActive)
            throw new PassValidationException($"Ground station '{station.Name}' is not active.");
        
        var start = request.StartTime.ToUniversalTime();
        var end = request.EndTime.ToUniversalTime();

        var stationConflict = await db.Passes.AnyAsync(p =>
            p.GroundStationId == request.GroundStationId &&
            (p.Status == PassStatus.Scheduled || p.Status == PassStatus.Completed) &&
            p.StartTime < end && start < p.EndTime);
        if (stationConflict) 
            throw new PassConflictException($"Ground station '{station.Name}' already has a pass during that window.");
        
        var satelliteConflict = await db.Passes.AnyAsync(p =>
            p.SatelliteId == request.SatelliteId &&
            (p.Status == PassStatus.Scheduled || p.Status == PassStatus.Completed) &&
            p.StartTime < end && start < p.EndTime
        );
        if (satelliteConflict)
        {
            throw new PassConflictException($"Satellite '{satellite.Name}' already has a pass during that window.");
        }

        var pass = new Pass
        {
            SatelliteId = satellite.Id,
            GroundStationId = station.Id,
            StartTime = start,
            EndTime = end
        };

        db.Passes.Add(pass);
        await db.SaveChangesAsync();

        pass.Satellite = satellite;
        pass.GroundStation = station;

        return ToResponse(pass);
    }

    public async Task<PassResponse?> CancelAsync(int id)
    {
        var pass = await db.Passes
            .Include(p => p.Satellite)
            .Include(p => p.GroundStation)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (pass is null) return null;

        pass.Status = PassStatus.Cancelled;
        await db.SaveChangesAsync();
        return ToResponse(pass);
    }
    private static PassResponse ToResponse(Pass p) =>
        new(p.Id, p.SatelliteId, p.Satellite.Name, p.GroundStationId, p.GroundStation.Name, 
            p.StartTime, p.EndTime, p.Status);
}