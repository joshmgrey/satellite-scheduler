using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SatelliteScheduler.Api.Dtos;
using SatelliteScheduler.Api.Services;
using SatelliteScheduler.Api.Services.Interfaces;

namespace SatelliteScheduler.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class SatellitesController(ISatelliteService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SatelliteResponse>>> GetAll() =>
        Ok(await service.GetAllAsync());
    
    [HttpGet("{id:int}")]
    public async Task<ActionResult<SatelliteResponse>> GetById(int id)
    {
        var satellite = await service.GetByIdAsync(id);
        return satellite is null ? NotFound() : Ok(satellite);
    }

    [HttpPost]
    [Authorize(Roles = "Operator")]
    public async Task<ActionResult<SatelliteResponse>> Create(CreateSatelliteRequest request)
    {
        try
        {
            var created = await service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (DuplicateNoradIdException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Operator")]
    public async Task<ActionResult<SatelliteResponse>> Update(int id, UpdateSatelliteRequest request)
    {
        var updated = await service.UpdateAsync(id, request);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Operator")]
    public async Task<IActionResult> Delete(int id) =>
        await service.DeleteAsync(id) ? NoContent() : NotFound();
}