using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SatelliteScheduler.Api.Dtos;
using SatelliteScheduler.Api.Exceptions;
using SatelliteScheduler.Api.Services;
using SatelliteScheduler.Api.Services.Interfaces;

namespace SatelliteScheduler.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class PassesController(IPassService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PassResponse>>> GetAll(
        [FromQuery] int? groundStationId,
        [FromQuery] int? satelliteId) =>
        Ok(await service.GetAllAsync(groundStationId, satelliteId));
    
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PassResponse>> GetById(int id)
    {
        var pass = await service.GetByIdAsync(id);
        return pass is null ? NotFound() : pass;
    }
    
    [HttpPost]
    [Authorize(Roles = "Operator")]
    public async Task<ActionResult<PassResponse>> Create(CreatePassRequest request)
    {
        try
        {
            var created = await service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (PassValidationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (PassConflictException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }
    
    [HttpPost("{id:int}/cancel")]
    [Authorize(Roles = "Operator")]
    public async Task<ActionResult<PassResponse>> Cancel(int id)
    {
        var pass = await service.CancelAsync(id);
        return pass is null ? NotFound() : Ok(pass);
    }
}