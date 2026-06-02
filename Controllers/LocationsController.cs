using Microsoft.AspNetCore.Mvc;
using ReviroBackend.Application.DTOs.Location;
using ReviroBackend.Application.Interfaces;

namespace ReviroBackend.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class LocationsController : ControllerBase
{
    private readonly ILocationService _locationService;

    public LocationsController(ILocationService locationService)
    {
        _locationService = locationService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LocationDto>>> GetLocations()
    {
        var locations = await _locationService.GetAllLocationsAsync();
        return Ok(locations);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LocationDto>> GetLocation(int id)
    {
        var location = await _locationService.GetLocationByIdAsync(id);
        if (location == null) return NotFound();
        return Ok(location);
    }

    [HttpPost("create")]
    public async Task<ActionResult<LocationDto>> CreateLocation([FromBody] CreateLocationDto dto)
    {
        var location = await _locationService.CreateLocationAsync(dto);
        return CreatedAtAction(nameof(GetLocation), new { id = location.Id }, location);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<LocationDto>> UpdateLocation(int id, [FromBody] UpdateLocationDto dto)
    {
        var location = await _locationService.UpdateLocationAsync(id, dto);
        return Ok(location);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteLocation(int id)
    {
        await _locationService.DeleteLocationAsync(id);
        return NoContent();
    }
}
