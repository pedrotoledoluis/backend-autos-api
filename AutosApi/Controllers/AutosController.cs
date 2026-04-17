using AutosApi.DTOs;
using AutosApi.Mappers;
using AutosApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AutosApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AutosController : ControllerBase
{
    private readonly IAutoRepository _repo;

    public AutosController(IAutoRepository repo) => _repo = repo;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AutoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<AutoDto>>> GetAll(CancellationToken ct)
    {
        var autos = await _repo.GetAllAsync(ct);
        return Ok(autos.Select(a => a.ToDto()));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AutoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AutoDto>> GetById(int id, CancellationToken ct)
    {
        var auto = await _repo.GetByIdAsync(id, ct);
        return auto is null ? NotFound() : Ok(auto.ToDto());
    }

    [HttpPost]
    [ProducesResponseType(typeof(AutoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AutoDto>> Create([FromBody] AutoDto dto, CancellationToken ct)
    {
        var auto = dto.ToEntity();
        await _repo.CreateAsync(auto, ct);
        return CreatedAtAction(nameof(GetById), new { id = auto.Id }, auto.ToDto());
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] AutoDto dto, CancellationToken ct)
    {
        var auto = dto.ToEntity();
        auto.Id = id;

        var updated = await _repo.UpdateAsync(auto, ct);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _repo.DeleteAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}
