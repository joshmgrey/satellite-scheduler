using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SatelliteScheduler.Api.Dtos;
using SatelliteScheduler.Api.Services.Interfaces;

namespace SatelliteScheduler.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/satellites/{satelliteId:int}/telemetry")]
public class TelemetryController(ITelemetryService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TelemetryResponse>>> GetRecent(
        int satelliteId, 
        [FromQuery] int limit = 50)
    {
        limit = Math.Clamp(limit, 1, 500);
        return Ok(await service.GetRecentAsync(satelliteId, limit));
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<TelemetryResponse>> GetById(int satelliteId, long id)
    {
        var telemetry = await service.GetByIdAsync(satelliteId, id);
        return telemetry is null ? NotFound() : Ok(telemetry);
    }
    
    [HttpGet("latest")]
    public async Task<ActionResult<TelemetryResponse>> GetLatest(int satelliteId)
    {
        var latest = await service.GetLatestAsync(satelliteId);
        return latest is null ? NotFound() : Ok(latest);
    }

    [HttpPost]
    [Authorize(Roles = "Operator")]
    public async Task<ActionResult<TelemetryResponse>> Add(int satelliteId, CreateTelemetryRequest request)
    {
        var created = await service.AddAsync(satelliteId, request);
        return created is null ? NotFound() : CreatedAtAction(nameof(GetById), new { satelliteId, id = created.Id }, created);
    }
}