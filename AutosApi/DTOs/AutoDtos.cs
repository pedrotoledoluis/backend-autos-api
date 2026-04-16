using System.ComponentModel.DataAnnotations;

namespace AutosApi.DTOs;

public record AutoReadDto(
    int Id,
    string Marca,
    string Modelo,
    int Anio,
    string TipoAuto,
    int CantidadAsientos,
    string Color,
    decimal Precio,
    bool Activo,
    DateTime FechaCreacion);

public class AutoWriteDto
{
    [Required, StringLength(50)]
    public string Marca { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Modelo { get; set; } = string.Empty;

    [Range(1900, 2100)]
    public int Anio { get; set; }

    [Required, StringLength(30)]
    public string TipoAuto { get; set; } = string.Empty;

    [Range(1, 20)]
    public int CantidadAsientos { get; set; }

    [Required, StringLength(30)]
    public string Color { get; set; } = string.Empty;

    [Range(0, 999999999)]
    public decimal Precio { get; set; }

    public bool Activo { get; set; } = true;
}
