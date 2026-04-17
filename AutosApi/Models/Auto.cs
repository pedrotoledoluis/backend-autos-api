namespace AutosApi.Models;

public class Auto
{
    public int Id { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int Anio { get; set; }
    public string TipoAuto { get; set; } = string.Empty;
    public int CantidadAsientos { get; set; }
    public string Color { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public bool Activo { get; set; }
    public DateTime FechaCreacion { get; set; }
}
