using AutosApi.Data;
using AutosApi.DTOs;
using AutosApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutosApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AutosController : ControllerBase
{
    private readonly AutosDbContext _db;

    public AutosController(AutosDbContext db) => _db = db;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AutoReadDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<AutoReadDto>>> GetAll()
    {
        var autos = await _db.Autos
            .AsNoTracking()
            .OrderBy(a => a.Id)
            .Select(a => ToReadDto(a))
            .ToListAsync();

        return Ok(autos);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AutoReadDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AutoReadDto>> GetById(int id)
    {
        var auto = await _db.Autos.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
        if (auto is null) return NotFound();
        return Ok(ToReadDto(auto));
    }

    [HttpPost]
    [ProducesResponseType(typeof(AutoReadDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AutoReadDto>> Create([FromBody] AutoWriteDto dto)
    {
        var auto = new Auto
        {
            Marca = dto.Marca,
            Modelo = dto.Modelo,
            Anio = dto.Anio,
            TipoAuto = dto.TipoAuto,
            CantidadAsientos = dto.CantidadAsientos,
            Color = dto.Color,
            Precio = dto.Precio,
            Activo = dto.Activo,
            FechaCreacion = DateTime.UtcNow
        };

        _db.Autos.Add(auto);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = auto.Id }, ToReadDto(auto));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] AutoWriteDto dto)
    {
        var auto = await _db.Autos.FirstOrDefaultAsync(a => a.Id == id);
        if (auto is null) return NotFound();

        auto.Marca = dto.Marca;
        auto.Modelo = dto.Modelo;
        auto.Anio = dto.Anio;
        auto.TipoAuto = dto.TipoAuto;
        auto.CantidadAsientos = dto.CantidadAsientos;
        auto.Color = dto.Color;
        auto.Precio = dto.Precio;
        auto.Activo = dto.Activo;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var auto = await _db.Autos.FirstOrDefaultAsync(a => a.Id == id);
        if (auto is null) return NotFound();

        _db.Autos.Remove(auto);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static AutoReadDto ToReadDto(Auto a) => new(
        a.Id, a.Marca, a.Modelo, a.Anio, a.TipoAuto,
        a.CantidadAsientos, a.Color, a.Precio, a.Activo, a.FechaCreacion);
}
