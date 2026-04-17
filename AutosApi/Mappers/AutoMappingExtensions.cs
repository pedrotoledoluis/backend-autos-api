using AutosApi.DTOs;
using AutosApi.Models;

namespace AutosApi.Mappers;

public static class AutoMappingExtensions
{
    public static AutoDto ToDto(this Auto auto) => new()
    {
        Id = auto.Id,
        Marca = auto.Marca,
        Modelo = auto.Modelo,
        Anio = auto.Anio,
        TipoAuto = auto.TipoAuto,
        CantidadAsientos = auto.CantidadAsientos,
        Color = auto.Color,
        Precio = auto.Precio,
        Activo = auto.Activo,
        FechaCreacion = auto.FechaCreacion
    };

    public static Auto ToEntity(this AutoDto dto) => new()
    {
        Marca = dto.Marca,
        Modelo = dto.Modelo,
        Anio = dto.Anio,
        TipoAuto = dto.TipoAuto,
        CantidadAsientos = dto.CantidadAsientos,
        Color = dto.Color,
        Precio = dto.Precio,
        Activo = dto.Activo
    };
}
