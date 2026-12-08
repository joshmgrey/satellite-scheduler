using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SatelliteScheduler.Api.Dtos;
using SatelliteScheduler.Api.Services;
using SatelliteScheduler.Api.Services.Interfaces;

namespace SatelliteScheduler.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class GroundStationsController(IGroundStationService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GroundStationResponse>>> GetAll() =>
        Ok(await service.GetAllAsync());
    
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GroundStationResponse>> GetById(int id)
    {
        var groundStation = await service.GetByIdAsync(id);
        return groundStation is null ? NotFound() : Ok(groundStation);
    }

    [HttpPost]
    [Authorize(Roles = "Operator")]
    public async Task<ActionResult<GroundStationResponse>> Create(CreateGroundStationRequest request)
    {
        try
        {
            var created = await service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (DuplicateGroundStationNameException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }
    
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Operator")]
    public async Task<ActionResult<GroundStationResponse>> Update(int id, UpdateGroundStationRequest request)
    {
        try
        {
            var updated = await service.UpdateAsync(id, request);
            return updated is null ? NotFound() : Ok(updated);
        }
        catch (DuplicateGroundStationNameException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Operator")]
    public async Task<IActionResult> Delete(int id) =>
        await service.DeleteAsync(id) ? NoContent() : NotFound();
}