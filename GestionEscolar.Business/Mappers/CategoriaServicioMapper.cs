using GestionEscolar.Model.DTOs.Peticion;
using GestionEscolar.Model.DTOs.Respuesta;
using GestionEscolar.Model.Entities;

namespace GestionEscolar.Business.Mappers;

public static class CategoriaServicioMapper
{
    public static CategoriaServicio MapToEntity(this CrearCategoriaServicioDto entity)
    {
        return new CategoriaServicio
        {
            Nombre = entity.Nombre,
            Descripcion = entity.Descripcion,
            Activo =  entity.Activo,
        };
    }

    public static CategoriaServicioDto MapToDto(this CategoriaServicio entity)
    {
        return new CategoriaServicioDto
        {
            Id =  entity.Id,
            Nombre = entity.Nombre,
            Descripcion = entity.Descripcion,
            Activo = entity.Activo
        };
    }

    public static IEnumerable<CategoriaServicioDto> MapToDto(this IEnumerable<CategoriaServicio>? entities)
    {
        if (entities == null) return Enumerable.Empty<CategoriaServicioDto>();
        
        return entities.Select(MapToDto);    
    }
}