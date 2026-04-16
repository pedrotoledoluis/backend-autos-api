using System.ComponentModel.DataAnnotations;

namespace AutosApi.Models;

public class Auto
{
    public int Id { get; set; }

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

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}
