using Microsoft.EntityFrameworkCore;
using SatelliteScheduler.Api.Data;
using SatelliteScheduler.Api.Dtos;
using SatelliteScheduler.Api.Models;
using SatelliteScheduler.Api.Services.Interfaces;

namespace SatelliteScheduler.Api.Services;

public class TelemetryService(AppDbContext db) : ITelemetryService
{
    public async Task<IReadOnlyList<TelemetryResponse>> GetRecentAsync(int satelliteId, int limit) =>
        await db.TelemetryReadings
            .Where(t => t.SatelliteId == satelliteId)
            .OrderByDescending(t => t.Timestamp)
            .ThenByDescending(t => t.Id)
            .Take(limit)
            .Select(t => ToResponse(t))
            .ToListAsync();

    public async Task<TelemetryResponse?> GetByIdAsync(int satelliteId, long id) =>
        await db.TelemetryReadings
            .Where(t => t.SatelliteId == satelliteId && t.Id == id)
            .Select(t => ToResponse(t))
            .FirstOrDefaultAsync();

    public async Task<TelemetryResponse?> GetLatestAsync(int satelliteId) =>
        await db.TelemetryReadings
            .Where(t => t.SatelliteId == satelliteId)
            .OrderByDescending(t => t.Timestamp)
            .ThenByDescending(t => t.Id)
            .Select(t => ToResponse(t))
            .FirstOrDefaultAsync();
    
    public async Task<TelemetryResponse?> AddAsync(int satelliteId, CreateTelemetryRequest request)
    {
        var satellite = await db.Satellites.FindAsync(satelliteId);
        if (satellite is null) return null;

        var timestamp = request.Timestamp.ToUniversalTime();

        var telemetry = new TelemetryReading
        {
            SatelliteId = satellite.Id,
            Timestamp = timestamp,
            BatteryPercent = request.BatteryPercent,
            TemperatureC = request.TemperatureC,
            SignalStrengthDbm = request.SignalStrengthDbm
        };

        db.TelemetryReadings.Add(telemetry);
        await db.SaveChangesAsync();

        telemetry.Satellite = satellite;

        return ToResponse(telemetry);
    }

    private static TelemetryResponse ToResponse(TelemetryReading t) =>
        new(t.Id, t.SatelliteId, t.Timestamp, t.BatteryPercent, t.TemperatureC, t.SignalStrengthDbm);
}