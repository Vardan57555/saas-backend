using Microsoft.AspNetCore.Mvc;
using ReviroBackend.Application.DTOs.NGO;
using ReviroBackend.Application.Interfaces;

namespace ReviroBackend.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class NGOsController : ControllerBase
{
    private readonly INGOService _ngoService;

    public NGOsController(INGOService ngoService)
    {
        _ngoService = ngoService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<NGODto>>> GetNGOs()
    {
        var ngos = await _ngoService.GetAllNGOsAsync();
        return Ok(ngos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<NGODto>> GetNGO(int id)
    {
        var ngo = await _ngoService.GetNGOByIdAsync(id);
        if (ngo == null) return NotFound();
        return Ok(ngo);
    }

    [HttpPost("create")]
    public async Task<ActionResult<NGODto>> CreateNGO([FromBody] CreateNGODto dto)
    {
        var ngo = await _ngoService.CreateNGOAsync(dto);
        return CreatedAtAction(nameof(GetNGO), new { id = ngo.Id }, ngo);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<NGODto>> UpdateNGO(int id, [FromBody] UpdateNGODto dto)
    {
        var ngo = await _ngoService.UpdateNGOAsync(id, dto);
        return Ok(ngo);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteNGO(int id)
    {
        await _ngoService.DeleteNGOAsync(id);
        return NoContent();
    }
}
